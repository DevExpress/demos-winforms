using System;
using OpenAI;
using DevExpress.AI.Demos;
using DevExpress.AIIntegration;
using Microsoft.Extensions.AI;

namespace XtraReportsDemos.AIOperations {
    public static class AIServicesRegistration {
        static bool isRegistered;
        public static void RegisterIfNeeded() {
            if (isRegistered)
                return;
            isRegistered = true;
            OpenAIClient azureOpenAIClient = AzureOpenAIConnection.CreateClient(new PromoteHttpStatusErrorsPipelineTransport());
#pragma warning disable OPENAI001 // Responses API is experimental
            IChatClient chatClient = azureOpenAIClient.GetResponsesClient().AsIChatClient("demo");
#pragma warning restore OPENAI001
            var container = AIExtensionsContainerDesktop.Default;
            container.RegisterChatClient(chatClient);
            container.RegisterAIExceptionHandler(new AIExceptionHandler());
        }
    }
}
