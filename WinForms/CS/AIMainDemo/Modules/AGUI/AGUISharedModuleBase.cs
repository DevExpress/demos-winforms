#if NET
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
#endif

namespace DevExpress.AI.Demos {
    public abstract class AGUISharedModuleBase : AgentModuleBase {
#if NET
        protected AGUISharedModuleBase() {
            ChatControl.ContentFormat = ResponseContentFormat.PlainText;
            ChatControl.UseStreaming = Utils.DefaultBoolean.False;
            ChatControl.ResponseReceived += ChatControl_ResponseReceived;
        }

        void ChatControl_ResponseReceived(object sender, AIChatControlResponseReceivedEventArgs e) {
            foreach(var message in e.Messages) {
                if(message.Visible == null && IsVisibleMessage(message))
                    message.Visible = true;
            }
        }

        // A response can include messages that contain only tool calls and tool results.
        // The AI Chat Control hides these messages by default. Override this method to show
        // the messages that the module's message template renders as UI.
        protected virtual bool IsVisibleMessage(BlazorChatMessage message) {
            return false;
        }
#endif
    }
}
