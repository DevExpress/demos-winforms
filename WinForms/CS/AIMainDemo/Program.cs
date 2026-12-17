using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Windows.Forms;
using OpenAI;
using DevExpress.AIIntegration;
using DevExpress.Data.Utils;
using DevExpress.XtraEditors;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using CommunityToolkit.VectorData.InMemory;


#if NET
using OpenAI.Responses;
using DevExpress.AI.Demos.Agents;
using DevExpress.AI.Demos.Agents.WorkflowVisualization;
using DevExpress.AIIntegration.Agents.Workflows;
using Microsoft.Agents.AI.Workflows;
using DevExpress.AI.Demos.Services;
using DevExpress.AIIntegration.Agents;
using DevExpress.AIIntegration.Chat;
using DevExpress.AI.Demos.AITools;
#endif

namespace DevExpress.AI.Demos {
    static class Program {
        static Program() {
            // Third-party assemblies (.dll) required to run the demo are embedded inside the executable.
            // This code loads these DLLs into the current AppDomain
            AppDomain.CurrentDomain.AssemblyResolve += (s, e) => OnAssemblyResolve(e);
        }

        static System.Reflection.Assembly OnAssemblyResolve(ResolveEventArgs e) {
            return DXperience.Demos.DemoHelper.DemoAssemblyResolve(e, typeof(Program).Assembly);
        }

#if NET
        const string AGUIHttpClientName = "AGUIClient";
#endif

        [STAThread]
        static void Main() {
            System.Runtime.ProfileOptimization.SetProfileRoot(AppContext.BaseDirectory);
            System.Runtime.ProfileOptimization.StartProfile("Startup.Profile");
            if(!SystemInformation.TerminalServerSession && Screen.AllScreens.Length > 1)
                WindowsFormsSettings.SetPerMonitorDpiAware();
            else
                WindowsFormsSettings.SetDPIAware();
            WindowsFormsSettings.UseUIAutomation = DevExpress.Utils.DefaultBoolean.True;
            WindowsFormsSettings.TrackWindowsAppMode = Utils.DefaultBoolean.True;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AzureOpenAIConnectionInput.AskIfMissing();
            AzureOpenAIConnection.ExportToProcessEnvironment();
            OpenAIClient azureOpenAIClient = AzureOpenAIConnection.CreateClient(new PromoteHttpStatusErrorsPipelineTransport(), new RateLimitRetryPolicy());
            var chatClient = azureOpenAIClient.GetResponsesClient().AsIChatClient("demo");
            var embeddingGenerator = azureOpenAIClient.GetEmbeddingClient("text-embedding-3-small")
                .AsIEmbeddingGenerator();

            /*
            For demonstration purposes, we're using a simple InMemoryCollection to store vectors in memory,
            with a CachingEmbeddingGenerator to load pre-calculated vectors into the vector collection
            during the SemanticSearch module initialization.
            In real-world applications, it's recommended to use a production-grade vector store.
            You can find the list of supported vector store connectors here:
            https://learn.microsoft.com/en-us/semantic-kernel/concepts/vector-store-connectors/out-of-the-box-connectors/?pivots=programming-language-csharp
            */
            var cachingEmbeddingGenerator = new Modules.SemanticSearch.CachingEmbeddingGenerator(embeddingGenerator);
            var collection = new InMemoryCollection<string, SemanticSearchModule.VectorStoreRecord>(SemanticSearchModule.VectorCollectionName,
                new InMemoryCollectionOptions { EmbeddingGenerator = cachingEmbeddingGenerator });
            
            var serviceCollection = new ServiceCollection();
#if NET
            // To avoid unintended coupling between DevExpress AI-powered Extensions and the tool-calling pipeline,
            // use separate IChatClient instances (one for AI-powered Extensions and one for the AI Chat Control with AITools).
            var toolsChatClientBuilder = chatClient
                        .AsBuilder()
                        .UseDXTools()
                        .UseFunctionInvocation(configure: (f) => { f.IncludeDetailedErrors = true; });

            serviceCollection.AddKeyedScoped<IChatResponseProvider>(RuntimeToolsAIModule.ToolsChatResponseProviderServiceKey, (sp, _) => {
                return toolsChatClientBuilder
                    .Build(sp)
                    .AsIChatResponseProvider();
            });

            // Agentic AI: build a function-invocation-enabled IChatClient for agent workflows
            var agentChatClient = chatClient
                        .AsBuilder()
                        .UseFunctionInvocation()
                        .Build();
            var agentFactory = new AgentFactory(agentChatClient);

            // Shakespearean Poet workflow on the DevExpress workflow response provider: the chat messages go to the first agent.
            serviceCollection.AddKeyedScoped<IChatResponseProvider>(WorkflowResponseStreamingModule.ServiceKey, (sp, _) => {
                return agentFactory.CreateShakespeareanPoetWorkflow().AsWorkflowChatResponseProvider();
            });

            // Purchase approval workflow on the DevExpress workflow response provider.
            // A singleton: the provider keeps a run that waits for an answer, so the answer must reach the same instance.
            // The checkpoints are stored in the request records (PurchaseRequestStore), so a request that waits for an answer
            // goes on from the same step after the chat is cleared or the application is restarted.
            // RunUpdated shows the state of each run in the grid. The assistant in front of the workflow answers questions
            // and starts the workflow when the employee asks to buy something.
            var purchaseRequests = PurchaseRequestStore.Default;
            IChatResponseProvider purchaseWorkflow = PurchaseApprovalWorkflow.Create(chatClient, purchaseRequests).AsWorkflowChatResponseProvider(
                new WorkflowResponseProviderOptions<string> {
                    InputFactory = GetConversationText,
                    CheckpointManager = CheckpointManager.CreateJson(purchaseRequests),
                    RunUpdated = args => PurchaseRunTracking.Apply(purchaseRequests, args),
                });
            serviceCollection.AddKeyedSingleton<IChatResponseProvider>(WorkflowVisualizationModule.ServiceKey,
                new PurchaseAssistant(chatClient, purchaseWorkflow, purchaseRequests));

            // Azure OpenAI Responses API with reasoning options
            serviceCollection.AddKeyedScoped<IChatResponseProvider>(ReasoningModule.ServiceKey, (sp, _) => {
                var baseOptions = new CreateResponseOptions {
                    ReasoningOptions = new ResponseReasoningOptions() {
                        ReasoningEffortLevel = ResponseReasoningEffortLevel.Medium,
                        ReasoningSummaryVerbosity = ResponseReasoningSummaryVerbosity.Detailed
                    }
                };
                var responsesClient = azureOpenAIClient.GetResponsesClient();
                var reasoningClient = responsesClient.AsIChatClient("demo-mini").AsBuilder().ConfigureOptions(x => {
                    x.RawRepresentationFactory = _ => baseOptions;
                }).Build();
                return reasoningClient.AsIChatResponseProvider();
            });

            // Simple AIAgent with tool calling
            serviceCollection.AddKeyedTransient<IChatResponseProvider>(ToolCallingAgentModule.ServiceKey, (sp, _) => {
                var agent = agentChatClient.AsAIAgent(
                    name: "ToolCallingAgent",
                    instructions: "You are a helpful assistant with access to utility tools. Use the available tools to answer user questions.",
                    tools: SimpleTools.Tools);
                var session = agent.CreateSessionAsync().GetAwaiter().GetResult();
                return agent.AsIChatResponseProvider(session);
            });

            // AG-UI: self-host a Kestrel server with the Weather Agent, Orders Agent, and Purchasing Agent (HITL) endpoints
            var aguiHost = AGUIHost.StartAsync(chatClient).GetAwaiter().GetResult();
            Application.ApplicationExit += (s, e) => aguiHost.Dispose();

            serviceCollection.AddHttpClient(AGUIHttpClientName, client => {
                client.Timeout = TimeSpan.FromSeconds(60);
            });
            serviceCollection.AddKeyedScoped<IChatResponseProvider>(AGUIToolRenderingModule.ServiceKey, (sp, _) => {
                var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
                return AgentFactory.CreateAGUIToolRenderingResponseProvider(
                    httpClientFactory.CreateClient(AGUIHttpClientName),
                    aguiHost.GetWeatherAgentEndpoint());
            });
            serviceCollection.AddKeyedTransient<IChatResponseProvider>(AGUIServerToolsModule.ServiceKey, (sp, _) => {
                var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
                return AgentFactory.CreateAGUIServerToolsResponseProvider(
                    httpClientFactory.CreateClient(AGUIHttpClientName),
                    aguiHost.GetOrdersAgentEndpoint());
            });
            serviceCollection.AddKeyedScoped<IChatResponseProvider>(AGUIHITLModule.ServiceKey, (sp, _) => {
                var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
                return AgentFactory.CreateAGUIHITLResponseProvider(
                    httpClientFactory.CreateClient(AGUIHttpClientName),
                    aguiHost.GetHITLAgentEndpoint());
            });

            // Tool Calling Approval
            var toolApprovalChatClient = azureOpenAIClient.GetResponsesClient().AsIChatClient("demo-mini")
                .AsBuilder()
                .ConfigureOptions(x => {
                    x.RawRepresentationFactory = _ => new CreateResponseOptions {
                        ReasoningOptions = new ResponseReasoningOptions() {
                            ReasoningEffortLevel = ResponseReasoningEffortLevel.Medium,
                            ReasoningSummaryVerbosity = ResponseReasoningSummaryVerbosity.Detailed
                        }
                    };
                })
                .UseFunctionInvocation()
                .Build();
            var toolApprovalAgent = AgentFactory.CreateToolApprovalAgent(toolApprovalChatClient);
            serviceCollection.AddKeyedTransient<IChatResponseProvider>(AIAgentWithToolApprovalModule.ServiceKey, (sp, _) => {
                var session = toolApprovalAgent.CreateSessionAsync().GetAwaiter().GetResult();
                return toolApprovalAgent.AsIChatResponseProvider(session);
            });

            // Customize Content Visualizations
            serviceCollection.AddKeyedTransient<IChatResponseProvider>(AIChatContentVisualizationsModule.ServiceKey, (sp, _) => {
                var session = toolApprovalAgent.CreateSessionAsync().GetAwaiter().GetResult();
                return toolApprovalAgent.AsIChatResponseProvider(session);
            });
#endif
            serviceCollection.AddChatClient(chatClient);
            serviceCollection.AddDevExpressAIDesktop(x => {
                x.RegisterAIExceptionHandler(new Helpers.AIExceptionHandler());
                x.RegisterVectorCollection(collection);
            });

            var mainForm = new frmMain();
            RateLimitMessage.Owner = mainForm;
            Application.Run(mainForm);
        }
#if NET

        // The purchase workflow reads the whole conversation: the employee may describe the request in several messages.
        static string GetConversationText(IEnumerable<ChatMessage> messages) {
            IEnumerable<string> lines = messages
                .Where(PurchaseAssistant.IsConversation)
                .Select(message => (message.Role == ChatRole.User ? "Employee: " : "Assistant: ") + message.Text);
            return string.Join("\n", lines);
        }
#endif
    }

}

