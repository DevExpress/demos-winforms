#If NET
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGUI.Abstractions;
using DevExpress.AI.Demos.Models;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using Microsoft.Extensions.AI;
#End If
Namespace DevExpress.AI.Demos

    Public Partial Class AGUIHITLModule
        Inherits AGUISharedModuleBase

#If NET
        public const string ServiceKey = nameof(AGUIHITLModule);

        public AGUIHITLModule() {
            InitializeComponent();
            ChatControl.SetMessageContentTemplate((message) => (builder) => {
                builder.OpenComponent<AGUIHITLMessageContentTemplate>(0);
                builder.AddAttribute(1, "Message", message);
                builder.AddAttribute(2, "SendContentsAsync", (Func<List<AIContent>, Task<bool>>)SendContentsAsync);
                builder.CloseComponent();
            });
        }

        protected override bool IsVisibleMessage(BlazorChatMessage message) {
            return message.Contents.Any(content => content is TextContent
                || content is InterruptRequestContent
                || content is IssuedOrderContent
                || content is OrderProcessContent);
        }

        // Sends the user's approval decision to the agent as an AG-UI interrupt response.
        // Returns false if the agent did not respond: the chat skips the message while the assistant is typing,
        // and shows provider errors and cancellation in the chat instead of throwing them.
        async Task<bool> SendContentsAsync(List<AIContent> contents) {
            bool responseReceived = false;
            EventHandler<AIChatControlResponseReceivedEventArgs> onResponseReceived = (sender, e) => responseReceived = true;
            ChatControl.ResponseReceived += onResponseReceived;
            try {
                await ChatControl.SendMessageAsync(contents);
            } finally {
                ChatControl.ResponseReceived -= onResponseReceived;
            }
            return responseReceived;
        }

        protected override string ChatClientServiceKey => ServiceKey;
        protected override PromptSuggestion[] PromptSuggestions => [
            new PromptSuggestion("Draft PO", "Prepare the purchase order from the selected requisition",
                "Raise a purchase order for 40 monitors (model DesktopLED 21) from Contoso Office Supplies. Ship the order to the LA office.", true)
        ];
        protected override string Icon => "&#x1F4DD;";
        protected override string Title => "Prepare a purchase order";
        protected override string Note =>
            "The predefined purchase order ignores any modifications you may have specified in the query. " +
            "The demo only illustrates how you can approve or deny a workflow step.";
#End If
    End Class
End Namespace
