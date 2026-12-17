#If NET
using DevExpress.AIIntegration.WinForms.Chat;
using DevExpress.DXperience.Demos;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;

namespace DevExpress.AI.Demos {
    public class AIRibbonMenuManager : RibbonMenuManager {
        readonly RibbonPageGroup chatGroup;
        AIChatControl chatControl;

        public AIRibbonMenuManager(RibbonMainForm form) : base(form) {
            chatGroup = form.ReservGroup1;
            chatGroup.Text = "Chat";
            var bbiClearChat = new BarButtonItem(Manager, "Clear Chat");
            bbiClearChat.RibbonStyle = RibbonItemStyles.Large;
            bbiClearChat.ImageOptions.ImageUri.Uri = "icon%20builder/actions_clear";
            bbiClearChat.ItemClick += (s, e) => chatControl?.ClearMessages();
            chatGroup.ItemLinks.Add(bbiClearChat);
        }
        public void ShowChatCommands(AIChatControl chatControl) {
            this.chatControl = chatControl;
            chatGroup.Visible = chatControl != null;
        }
        public void HideChatCommands(AIChatControl chatControl) {
            if(this.chatControl != chatControl)
                return;
            ShowChatCommands(null);
        }
    }
}
#End If
