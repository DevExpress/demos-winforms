#If NET
using System;
using System.Linq;
using System.Threading.Tasks;
using DevExpress.AI.Demos.Agents.AGUIServerTools;
using DevExpress.AI.Demos.Models;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
#End If
Namespace DevExpress.AI.Demos

    Public Partial Class AGUIServerToolsModule
        Inherits AGUISharedModuleBase

#If NET
        public const string ServiceKey = nameof(AGUIServerToolsModule);

        public AGUIServerToolsModule() {
            InitializeComponent();
            ChatControl.SetMessageContentTemplate((message) => (builder) => {
                builder.OpenComponent<AGUIServerToolsMessageContentTemplate>(0);
                builder.AddAttribute(1, "Message", message);
                builder.AddAttribute(2, "ShowOrderDetailsAsync", (Func<string, Task>)ShowOrderDetailsAsync);
                builder.AddAttribute(3, "DeleteOrderAsync", (Func<OrderSummary, Task>)DeleteOrderAsync);
                builder.CloseComponent();
            });
        }

        protected override bool IsVisibleMessage(BlazorChatMessage message) {
            return message.FunctionCalls.Any(functionCall => IsOrderToolResult(functionCall) || IsOrderNotFoundResult(functionCall));
        }

        // get_order_details returns null for an unknown order id. The message template displays a "not found" note for such a result.
        internal static bool IsOrderNotFoundResult(AIChatFunctionCall functionCall) {
            if(functionCall.Request?.Name != AGUIServerToolsFunctions.GetOrderDetailsToolName || functionCall.Result == null)
                return false;
            var json = functionCall.Result.Result as string;
            return functionCall.Result.Result == null || json != null && json.Trim() == "null";
        }

        static bool IsOrderToolResult(AIChatFunctionCall functionCall) {
            var toolName = functionCall.Request?.Name;
            var isOrderTool = toolName == AGUIServerToolsFunctions.GetOrdersToolName
                || toolName == AGUIServerToolsFunctions.GetOrderDetailsToolName
                || toolName == AGUIServerToolsFunctions.DeleteOrderToolName;
            var json = functionCall.Result?.Result as string;
            return isOrderTool && json != null && IsJson(json);
        }

        static bool IsJson(string value) {
            value = value.TrimStart();
            return value.StartsWith("{") || value.StartsWith("[");
        }

        Task ShowOrderDetailsAsync(string orderId) {
            return ChatControl.SendMessageAsync($"Show details for order {orderId}");
        }

        Task DeleteOrderAsync(OrderSummary order) {
            return ChatControl.SendMessageAsync($"Delete order {order.OrderId}/{order.Customer}");
        }

        protected override string ChatClientServiceKey => ServiceKey;
        protected override PromptSuggestion[] PromptSuggestions => [
            new PromptSuggestion("List orders", "Display all open orders", "Show me the current orders", true),
            new PromptSuggestion("Order PO-246946", "Open details for order PO-246946", "Show details for order PO-246946", true)
        ];
        protected override string Icon => "&#x1F4E6;";
        protected override string Title => "Ask about active orders";
#End If
    End Class
End Namespace
