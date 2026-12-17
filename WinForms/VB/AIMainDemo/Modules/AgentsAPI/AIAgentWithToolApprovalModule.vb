#If NET
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.Chat;
using DevExpress.Utils;
using DevExpress.XtraDataLayout;
using DevExpress.XtraEditors;
#End If
Namespace DevExpress.AI.Demos

    Public Partial Class AIAgentWithToolApprovalModule
        Inherits AgentModuleBase

#If NET
        public const string ServiceKey = nameof(AIAgentWithToolApprovalModule);

        public AIAgentWithToolApprovalModule() {
            InitializeComponent();
            ApplyOptions();
        }

        protected override Type GetOptionsType() => typeof(AIAgentWithToolApprovalModuleOptions);
        protected new AIAgentWithToolApprovalModuleOptions Options => (AIAgentWithToolApprovalModuleOptions)base.Options;

        protected override void OnOptionsFieldRetrieved(FieldRetrievedEventArgs e) {
            if(e.FieldName == nameof(Options.ToolApprovalResponseMode)) {
                e.Item.TextLocation = Locations.Top;
                if(e.Control is ComboBoxEdit cbEdit)
                    cbEdit.Properties.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
            }
        }
        protected override void OptionsPropertyChanged(object sender, PropertyChangedEventArgs e) {
            ApplyOptions();
        }
        void ApplyOptions() {
            ChatControl.AlwaysApproveButtonVisible = Options.AlwaysApproveButtonVisible ? DefaultBoolean.True : DefaultBoolean.False;
            ChatControl.ToolApprovalResponseMode = Options.ToolApprovalResponseMode;
        }

        protected override string ChatClientServiceKey => ServiceKey;
        protected override PromptSuggestion[] PromptSuggestions => [
            new PromptSuggestion("Update inactive accounts", "Move inactive Texas accounts to the Tier 2 service level.", "Move all inactive accounts in Texas to the Tier 2 service level.", false),
            new PromptSuggestion("Remind late payers", "Send a payment reminder to clients with overdue invoices.", "Send a payment reminder to all clients with overdue invoices.", false),
            new PromptSuggestion("Archive old orders", "Archive all orders placed before 2020.", "Archive all orders placed before 2020.", false)
        ];
        protected override string Icon => "&#x1F6E1;&#xFE0F;";
        protected override string Title => "AI Chat with Tool Calling Approval";
        protected override string Description =>
            """
            For your security, sensitive AI actions require your final review and approval before execution.
            Choose a suggestion below or enter your own prompt.
            """;
#End If
    End Class
#If NET
    public class AIAgentWithToolApprovalModuleOptions : AgentModuleOptionsBase {
        bool alwaysApproveButtonVisible;
        [Display(Name = "Show Always Approve Button")]
        public bool AlwaysApproveButtonVisible {
            get { return alwaysApproveButtonVisible; }
            set {
                alwaysApproveButtonVisible = value;
                NotifyPropertyChanged(nameof(AlwaysApproveButtonVisible));
            }
        }

        AIChatToolApprovalResponseMode toolApprovalResponseMode = AIChatToolApprovalResponseMode.Manual;
        [Display(Name = "Response Mode")]
        public AIChatToolApprovalResponseMode ToolApprovalResponseMode {
            get { return toolApprovalResponseMode; }
            set {
                toolApprovalResponseMode = value;
                NotifyPropertyChanged(nameof(ToolApprovalResponseMode));
            }
        }
    }
#End If
End Namespace
