#If NET
using System;
using System.Linq;
using System.Threading.Tasks;
using AGUI.Abstractions;
using DevExpress.AI.Demos.Agents;
using DevExpress.AI.Demos.Agents.AGUIServerTools;
using DevExpress.AI.Demos.Agents.AGUIHITL;
using DevExpress.AI.Demos.Agents.AGUIToolRendering;
using DevExpress.AI.Demos.Services.AGUIServerTools;
using DevExpress.AI.Demos.Services.AGUIToolRendering;
using DevExpress.AI.Demos.Services.AGUIHITL;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace DevExpress.AI.Demos.Services {
    /// <summary>
    /// Self-hosts a minimal ASP.NET Core Kestrel server that exposes AG-UI
    /// endpoints for the demo agents in the WinForms process.
    /// </summary>
    public sealed class AGUIHost : IAsyncDisposable, IDisposable {
        const string WeatherAgentName = "WeatherAgent";
        const string OrdersAgentName = "OrdersAgent";
        const string HITLAgentName = "HITLAgent";

        const string WeatherAgentPath = "/api/chat/weather-agent";
        const string OrdersAgentPath = "/api/chat/orders-agent";
        const string HITLAgentPath = "/api/chat/hitl-agent";

        WebApplication app;
        string baseUrl;

        AGUIHost() { }

        public string BaseUrl => baseUrl;

        public static async Task<AGUIHost> StartAsync(IChatClient chatClient) {
            var host = new AGUIHost();

            var builder = WebApplication.CreateBuilder();
            builder.Services.AddSingleton<IChatClient>(new NonDisposingChatClient(chatClient));
            builder.Services.AddAGUIServer();
            // The HITL agent pauses with an AG-UI interrupt, and the client answers it in the next request.
            // Register the interrupt content types so that the endpoints can serialize and read them.
            builder.Services.Configure<JsonOptions>(options => AGUIJsonUtilities.RegisterInterruptContentTypes(options.SerializerOptions));

            builder.Services.AddSingleton<AGUIToolRenderingWeatherService>();
            builder.Services.AddSingleton<AGUIToolRenderingFunctions>();
            var weatherAgent = builder.Services.AddAIAgent(WeatherAgentName, (provider, name) => {
                var weatherTools = provider.GetRequiredService<AGUIToolRenderingFunctions>();
                return new AgentFactory(provider.GetRequiredService<IChatClient>()).CreateWeatherAgent(weatherTools.GetWeatherTool(), name);
            });

            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<IAGUIServerToolsOrderDataProvider, AGUIServerToolsOrderDataProvider>();
            builder.Services.AddSingleton<IAGUIServerToolsOrderRepository, AGUIServerToolsOrderRepository>();
            builder.Services.AddSingleton<AGUIServerToolsFunctions>();
            var ordersAgent = builder.Services.AddAIAgent(OrdersAgentName, (provider, name) => {
                var ordersTools = provider.GetRequiredService<AGUIServerToolsFunctions>();
                return new AgentFactory(provider.GetRequiredService<IChatClient>()).CreateOrdersAgent(ordersTools.GetOrdersTools(), name);
            });

            builder.Services.AddSingleton<AGUIHITLRepository>();
            var hitlAgent = builder.Services.AddAIAgent(HITLAgentName, (provider, name) => {
                // The workflow client produces the whole AG-UI event stream itself,
                // so the agent uses it as is, without the default function invocation.
                var workflowClient = new AGUIHITLServerSideChatClient(provider.GetRequiredService<AGUIHITLRepository>(), provider.GetRequiredService<IChatClient>());
                return workflowClient.AsAIAgent(new ChatClientAgentOptions {
                    Name = name,
                    UseProvidedChatClientAsIs = true
                });
            });

            builder.WebHost.UseUrls("http://127.0.0.1:0");

            host.app = builder.Build();
            host.app.MapAGUIServer(weatherAgent, WeatherAgentPath);
            host.app.MapAGUIServer(ordersAgent, OrdersAgentPath);
            host.app.MapAGUIServer(hitlAgent, HITLAgentPath);

            await host.app.StartAsync().ConfigureAwait(false);

            var server = host.app.Services.GetRequiredService<IServer>();
            var addressesFeature = server.Features.Get<IServerAddressesFeature>();
            host.baseUrl = addressesFeature?.Addresses.FirstOrDefault()?.TrimEnd('/') ?? "http://localhost:5099";

            return host;
        }

        public string GetWeatherAgentEndpoint() => baseUrl + WeatherAgentPath;
        public string GetOrdersAgentEndpoint() => baseUrl + OrdersAgentPath;
        public string GetHITLAgentEndpoint() => baseUrl + HITLAgentPath;

        private bool _disposed;
        public void Dispose() {
            if(_disposed) return;
            (app as IDisposable)?.Dispose();
            _disposed = true;
        }
        public async ValueTask DisposeAsync() {
            if(_disposed) return;
            if(app is not null)
                await app.DisposeAsync().ConfigureAwait(false);
            _disposed = true;
        }

        // The agents are disposed with the host.
        // This wrapper keeps them from disposing the chat client that the rest of the application shares.
        sealed class NonDisposingChatClient : DelegatingChatClient {
            public NonDisposingChatClient(IChatClient innerClient) : base(innerClient) { }

            protected override void Dispose(bool disposing) { }
        }
    }
}
#End If
