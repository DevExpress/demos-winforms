using System.Collections.Generic;
#if NET
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.Chat;
#endif

namespace DevExpress.AI.Demos {
    public partial class ToolCallingAgentModule : AgentModuleBase {
#if NET
        public const string ServiceKey = nameof(ToolCallingAgentModule);

        public ToolCallingAgentModule() {
            InitializeComponent();
            ChatControl.VisibleContentType = AIChatVisibleContentTypes.FunctionCallInfo;
        }

        protected override string ChatClientServiceKey => ServiceKey;
        protected override PromptSuggestion[] PromptSuggestions => [
            new PromptSuggestion("Current UTC Time", "System Information", "What is the current UTC time?", false),
            new PromptSuggestion("Add Numbers", "Math Operation", "What is the sum of 42 and 58?", false),
            new PromptSuggestion("Reverse Text", "String Function", "Reverse the text 'Hello, World!'.", false)
        ];
        protected override string Icon => "&#x1F527;";
        protected override string Title => "Tool Call Visualization";
        protected override string Description =>
            """
            This simple <strong>AI Agent</strong> is equipped with tools to retrieve the current time,
            add numbers, and reverse text.
            Choose a suggestion below or ask the agent to use one of its tools.
            """;
#endif
    }
}
