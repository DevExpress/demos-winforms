#If NET
using System;
using System.Threading.Tasks;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.Chat;
using Microsoft.AspNetCore.Components;
#End If
Namespace DevExpress.AI.Demos

    Public Partial Class AIChatContentVisualizationsModule
        Inherits AgentModuleBase

#If NET
        public const string ServiceKey = nameof(AIChatContentVisualizationsModule);

        public AIChatContentVisualizationsModule() {
            InitializeComponent();
            ChatControl.SetReasoningContentTemplate(CreateTemplate(AIChatContentVisualizationKind.Reasoning));
            ChatControl.SetFunctionCallInfoContentTemplate(CreateTemplate(AIChatContentVisualizationKind.FunctionCalls));
            ChatControl.SetToolApprovalContentTemplate(CreateTemplate(AIChatContentVisualizationKind.ToolApproval));
        }

        RenderFragment<BlazorChatMessage> CreateTemplate(AIChatContentVisualizationKind kind) {
            Func<AIChatToolApprovalRequest, Task> approveAsync = ApproveAsync;
            Func<AIChatToolApprovalRequest, Task> rejectAsync = RejectAsync;
            return message => builder => {
                builder.OpenComponent<AIChatContentVisualizationsTemplate>(0);
                builder.AddAttribute(1, nameof(AIChatContentVisualizationsTemplate.Kind), kind);
                builder.AddAttribute(2, nameof(AIChatContentVisualizationsTemplate.Message), message);
                builder.AddAttribute(3, nameof(AIChatContentVisualizationsTemplate.ApproveAsync), approveAsync);
                builder.AddAttribute(4, nameof(AIChatContentVisualizationsTemplate.RejectAsync), rejectAsync);
                builder.CloseComponent();
            };
        }

        Task ApproveAsync(AIChatToolApprovalRequest request) => ChatControl.ApproveRequestAsync(request);
        Task RejectAsync(AIChatToolApprovalRequest request) => ChatControl.RejectRequestAsync(request);

        protected override string ChatClientServiceKey => ServiceKey;
        protected override PromptSuggestion[] PromptSuggestions => [
            new PromptSuggestion("Update inactive accounts", "Move inactive Texas accounts to the Tier 2 service level.", "Move all inactive accounts in Texas to the Tier 2 service level.", false),
            new PromptSuggestion("Remind late payers", "Send a payment reminder to clients with overdue invoices.", "Send a payment reminder to all clients with overdue invoices.", false),
            new PromptSuggestion("Archive old orders", "Archive all orders placed before 2020.", "Archive all orders placed before 2020.", false)
        ];
        protected override string Icon => null;
        protected override string Title => null;
#End If
    End Class
End Namespace
