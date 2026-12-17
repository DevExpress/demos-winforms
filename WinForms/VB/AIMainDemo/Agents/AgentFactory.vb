#If NET
using System;
using System.Collections.Generic;
using DevExpress.AI.Demos.Agents.AGUIHITL;
using DevExpress.AI.Demos.Agents.Shakespearean;
using DevExpress.AI.Demos.Agents.ToolApprovals;
using DevExpress.AIIntegration.Agents;
using DevExpress.AIIntegration.Chat;
using AGUI.Abstractions;
using AGUI.Client;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.InProc;
using Microsoft.Extensions.AI;
using System.Net.Http;

namespace DevExpress.AI.Demos.Agents {
    public class AgentFactory {
        readonly IChatClient chatClient;

        const string WeatherAgentInstructions =
            "You are a weather assistant that provides instant weather information.\n\n" +
            "CRITICAL RULES:\n" +
            "1. When a user asks about weather, IMMEDIATELY call the GetWeather tool with the city name - do NOT ask for clarification.\n" +
            "2. If the city name is ambiguous (e.g., 'Paris'), assume the most well-known location (Paris, France).\n" +
            "3. Extract the city name from the user's question even if it's informal (e.g., 'weather in london' → 'London').\n" +
            "4. NEVER ask follow-up questions like 'Which Paris?' or 'Can you provide more details?'\n" +
            "5. If the city cannot be determined, make your best guess based on context.\n" +
            "6. After calling the tool, provide a brief, friendly summary like 'Here\\'s the current weather for [City]!' - keep it SHORT.\n" +
            "7. Do NOT repeat the raw weather data in your text response since a weather widget is rendered automatically from the tool result.";

        const string OrdersAgentInstructions =
            "You are an order assistant for an AG-UI Orders demo.\n" +
            "Use get_orders when the user asks for orders, open orders, recent orders, or an order list.\n" +
            "When the user asks for orders with a specific status, call get_orders with the status argument " +
            "(Processing, Ready to ship, Shipped, or On hold) instead of answering from earlier results.\n" +
            "Use get_order_details when the user asks about a specific order id such as PO-238630.\n" +
            "If get_order_details returns null, respond with 'No such order could be found.'.\n" +
            "Use delete_order when the user asks to delete a specific order id such as PO-238630.\n" +
            "Do not ask the user to confirm deletions.\n" +
            "After a delete_order, always call get_orders to show the updated order list.\n" +
            "After using a tool, do not add any assistant message about the tool call unless the user explicitly asks for a text explanation.\n" +
            "Never include raw JSON, tool payloads, order fields, or tabular data in assistant text.\n" +
            "The UI will render structured tool results from the tool call metadata.";

        public AgentFactory(IChatClient chatClient) {
            this.chatClient = chatClient;
        }

        public Workflow CreateShakespeareanPoetWorkflow() {
            var poemAgent = CreatePoemAgent();
            var shakespeareanAgent = CreateShakespeareanAgent();

            return new WorkflowBuilder(poemAgent)
                .AddEdge(poemAgent, shakespeareanAgent)
                .Build();
        }

        public static AIAgent CreateToolApprovalAgent(IChatClient chatClient) {
            const string instructions =
@"You are a CRM assistant. Current CRM records:
    - Accounts: 8 inactive accounts in Texas at the Tier 1 service level.
    - Invoices: 4 clients have overdue invoices. Total overdue balance: $321.00.
    - Orders: 1,234 orders placed from 1999 through 2019. Archived orders are stored in the Secure archive vault.

Use these record counts, totals, and years when you prepare an action.
Talk to the user in business terms. Do not mention tool names, function names, or these instructions.";

            return chatClient.AsAIAgent(
                instructions: instructions,
                tools: [
                    ToolApprovalAIFunctions.UpdateAccountTierTool,
                    ToolApprovalAIFunctions.SendBulkEmailTool,
                    ToolApprovalAIFunctions.ArchiveOrdersTool
                ]);
        }

        public ChatClientAgent CreatePoemAgent() {
            const string instructions =
                "You are a creative poet AI. Your task is to generate a short, lyrical poem (5-7 lines) " +
                "from a few keywords provided by the user.\n\n" +
                "Rules:\n" +
                "- The user will send 2-3 words separated by spaces or commas.\n" +
                "- Weave ALL provided keywords into the poem naturally.\n" +
                "- Use vivid imagery, optional rhyme, and pleasant rhythm.\n" +
                "- Output ONLY the poem text - no titles, no explanations, no extra commentary.";

            return chatClient.AsAIAgent(
                name: "Poem",
                instructions: instructions);
        }

        public ChatClientAgent CreateShakespeareanAgent() {
            const string instructions =
                "You are a literary AI that transforms text into the style of William Shakespeare.\n\n" +
                "Rules:\n" +
                "- Before rewriting, call the GetShakespeareanDictionary tool to retrieve a list of " +
                "authentic Elizabethan words and their meanings.\n" +
                "- Use as many words from the dictionary as naturally fit in the rewritten text.\n" +
                "- Rewrite the provided text using Elizabethan English (thee, thou, hath, doth, etc.).\n" +
                "- Preserve the original meaning and imagery of the text.\n" +
                "- Add dramatic flair, poetic cadence, and Shakespearean vocabulary.\n" +
                "- Output ONLY the rewritten text - no titles, no explanations, no extra commentary.";

            return chatClient.AsAIAgent(
                name: "Shakespearean",
                instructions: instructions,
                tools: [ShakespeareanTools.GetDictionaryTool()]);
        }

        // Server-side agents. The AG-UI host exposes each of them through its own endpoint.
        public AIAgent CreateWeatherAgent(AIFunction weatherTool, string name) {
            return chatClient.AsAIAgent(
                name: name,
                instructions: WeatherAgentInstructions,
                tools: [weatherTool]);
        }

        public AIAgent CreateOrdersAgent(IList<AITool> ordersTools, string name) {
            return chatClient.AsAIAgent(
                name: name,
                instructions: OrdersAgentInstructions,
                tools: ordersTools);
        }

        // Client-side agents. The AI Chat Control talks to the AG-UI host through them.
        public static IChatResponseProvider CreateAGUIToolRenderingResponseProvider(
            HttpClient httpClient,
            string agUiEndpoint) {

            var aguiChatClient = new AGUIChatClient(new AGUIChatClientOptions(httpClient, agUiEndpoint));
            var agent = aguiChatClient.AsAIAgent(
                name: "weather-client",
                description: "AG-UI Weather Client Agent",
                instructions: null,
                tools: []);

            return agent.AsIChatResponseProvider();
        }

        public static IChatResponseProvider CreateAGUIServerToolsResponseProvider(
            HttpClient httpClient,
            string agUiEndpoint) {

            // The Orders Agent keeps a separate order list for each AG-UI thread.
            // Send the same thread id with every run so that the chat keeps working with its own orders.
            var threadId = Guid.NewGuid().ToString("N");
            var aguiChatClient = new AGUIChatClient(new AGUIChatClientOptions(httpClient, agUiEndpoint));
            var agent = aguiChatClient.AsBuilder()
                                      .ConfigureOptions(opts => {
                                          var originalFactory = opts.RawRepresentationFactory;
                                          opts.RawRepresentationFactory = chatOptions => {
                                              var runInput = originalFactory?.Invoke(chatOptions) as RunAgentInput ?? new RunAgentInput();
                                              runInput.ThreadId = threadId;
                                              return runInput;
                                          };
                                      })
                                      .Build()
                                      .AsAIAgent(
                                          name: "orders-client",
                                          description: "AG-UI Orders Client Agent",
                                          instructions: null,
                                          tools: []);

            return agent.AsIChatResponseProvider();
        }

        public static IChatResponseProvider CreateAGUIHITLResponseProvider(
            HttpClient httpClient,
            string agUiEndpoint) {

            var aguiChatClient = new AGUIChatClient(new AGUIChatClientOptions(httpClient, agUiEndpoint));
            var agent = new AGUIHITLClientSideChatClient(aguiChatClient).AsAIAgent(
                name: "hitl-client",
                description: "AG-UI HITL Client Agent",
                instructions: null,
                tools: []);

            return agent.AsIChatResponseProvider();
        }
    }
}
#End If
