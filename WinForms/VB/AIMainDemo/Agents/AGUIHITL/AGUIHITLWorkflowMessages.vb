#If NET
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using AGUI.Abstractions;
using DevExpress.AI.Demos.Models;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos.Agents.AGUIHITL {
    // Creates the AG-UI events of the purchase order workflow and reads the user's approval decision.
    public static class AGUIHITLWorkflowMessages {
        const string ActivityType = "PURCHASE_ORDER_FLOW";
        public const string PurchaseOrderIssuedEventName = "purchase-order-issued";
        public const string PurchaseOrderRejectedEventName = "purchase-order-rejected";

        static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        static readonly JsonElement ApprovalResponseSchema = JsonDocument.Parse(
            """
            {
              "type": "object",
              "properties": {
                "action": { "type": "string", "enum": ["approve", "reject"] },
                "purchaseProcessId": { "type": "string" },
                "purchaseOrder": { "type": "object" }
              },
              "required": ["action", "purchaseProcessId"]
            }
            """).RootElement.Clone();

        // An activity snapshot that replaces the previous snapshot with the same message id.
        public static ChatResponseUpdate ProcessUpdate(PurchaseOrderProcess process) {
            return new ChatResponseUpdate {
                Role = ChatRole.Assistant,
                RawRepresentation = new ActivitySnapshotEvent {
                    MessageId = process.Id,
                    ActivityType = ActivityType,
                    Replace = true,
                    Content = JsonSerializer.SerializeToElement(process, JsonOptions)
                }
            };
        }

        // An AG-UI interrupt: the run ends and waits for the user's decision.
        public static ChatResponseUpdate ApprovalRequest(string processId, PurchaseOrder purchaseOrder) {
            return new ChatResponseUpdate {
                Role = ChatRole.Assistant,
                Contents = new List<AIContent> {
                    new InterruptRequestContent($"approve-{processId}") {
                        Reason = InterruptReasons.Confirmation,
                        Message = "Approve or reject the purchase order draft.",
                        Metadata = JsonSerializer.SerializeToElement(new PurchaseOrderApprovalRequest(processId, purchaseOrder), JsonOptions),
                        ResponseSchema = ApprovalResponseSchema
                    }
                }
            };
        }

        public static ChatResponseUpdate TextUpdate(string text) {
            return new ChatResponseUpdate {
                Role = ChatRole.Assistant,
                Contents = new List<AIContent> { new TextContent(text) }
            };
        }

        public static ChatResponseUpdate IssuedPurchaseOrder(PurchaseOrder purchaseOrder) {
            return new ChatResponseUpdate {
                Role = ChatRole.Assistant,
                RawRepresentation = new CustomEvent {
                    Name = PurchaseOrderIssuedEventName,
                    Value = JsonSerializer.SerializeToElement(purchaseOrder, JsonOptions)
                }
            };
        }

        public static bool TryReadApprovalDecision(IEnumerable<ChatMessage> messages, out ApprovalDecision decision) {
            decision = null;
            // Only the latest message can resume the workflow. Earlier responses in the history were already handled.
            var response = messages.LastOrDefault()?.Contents
                .OfType<InterruptResponseContent>()
                .LastOrDefault();
            if(response?.Payload == null || response.Payload.Value.ValueKind != JsonValueKind.Object)
                return false;
            decision = response.Payload.Value.Deserialize<ApprovalDecision>(JsonOptions);
            return decision != null;
        }
    }
}
#End If
