using System.Collections.Generic;
#if NET
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using Microsoft.AspNetCore.Components;
#endif

namespace DevExpress.AI.Demos {
    public partial class WorkflowResponseStreamingModule : AgentModuleBase {
#if NET
        public const string ServiceKey = nameof(WorkflowResponseStreamingModule);

        public WorkflowResponseStreamingModule() {
            InitializeComponent();
        }

        protected override string ChatClientServiceKey => ServiceKey;
        // The chat shows a workflow run with a message template.
        protected override RenderFragment<BlazorChatMessage> MessageContentTemplate => message => builder => {
            builder.OpenComponent<WorkflowResponseStreamingTemplate>(0);
            builder.AddAttribute(1, nameof(WorkflowResponseStreamingTemplate.Message), message);
            builder.CloseComponent();
        };
        protected override PromptSuggestion[] PromptSuggestions => [
            new PromptSuggestion("Moon, whisper, ocean", "Tranquil & Mystical", "moon, whisper, ocean", false),
            new PromptSuggestion("Fire, dream, shadow", "Heroic & Hopeful", "fire, dream, shadow", false),
            new PromptSuggestion("Rose, thunder, silence", "Romantic & Contemplative", "rose, thunder, silence", false)
        ];
        protected override string Icon => "&#x1F3AD;";
        protected override string Title => "Workflow Response Streaming";
        protected override string Description =>
            """
            This demo implements a two-step Shakespearean Poet pipeline
            and uses the DevExpress workflow response provider.
            The chat shows the output of each agent in real time. Enter <strong>2 or 3 keywords</strong> to get started.
            """;
#endif
    }
}
