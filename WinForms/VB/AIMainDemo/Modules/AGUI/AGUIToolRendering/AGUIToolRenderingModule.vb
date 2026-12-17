#If NET
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.Blazor.Chat;
#End If
Namespace DevExpress.AI.Demos

    Public Partial Class AGUIToolRenderingModule
        Inherits AGUISharedModuleBase

#If NET
        public const string ServiceKey = nameof(AGUIToolRenderingModule);

        public AGUIToolRenderingModule() {
            InitializeComponent();
            ChatControl.SetMessageContentTemplate((message) => (builder) => {
                builder.OpenComponent<AGUIToolRenderingMessageContentTemplate>(0);
                builder.AddAttribute(1, "Message", message);
                builder.CloseComponent();
            });
        }

        protected override string ChatClientServiceKey => ServiceKey;
        protected override PromptSuggestion[] PromptSuggestions => [
            new PromptSuggestion("Weather in London", "Check the weather in the UK capital", "What's the weather in London?", false),
            new PromptSuggestion("Weather in Tokyo", "Check the weather in Japan's capital", "How's the weather looking in Tokyo?", false),
            new PromptSuggestion("Weather in New York", "Check the weather in New York (the Big Apple)", "Tell me about the weather in New York.", false)
        ];
        protected override string Icon => "&#x1F324;&#xFE0F;";
        protected override string Title => "Ask about the weather in any city";
#End If
    End Class
End Namespace
