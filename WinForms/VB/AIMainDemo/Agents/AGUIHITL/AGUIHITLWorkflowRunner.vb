#If NET
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using DevExpress.AI.Demos.Models;
using DevExpress.AI.Demos.Services.AGUIHITL;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos.Agents.AGUIHITL {
    // A deterministic purchase order workflow. It drafts the order, pauses for the user's approval,
    // and issues the order after the user approves it.
    public class AGUIHITLWorkflowRunner {
        readonly AGUIHITLRepository repository;

        public AGUIHITLWorkflowRunner(AGUIHITLRepository repository) {
            this.repository = repository;
        }

        // requestedQuantity is the quantity from the user's request. If it is null, the draft uses the requisition quantity.
        public IAsyncEnumerable<ChatResponseUpdate> StartAsync(int? requestedQuantity, CancellationToken cancellationToken = default) {
            return AGUIHITLChatResponseUpdateStream.Create((writer, token) => StartCoreAsync(writer, requestedQuantity, token), cancellationToken);
        }

        public IAsyncEnumerable<ChatResponseUpdate> ContinueAsync(ApprovalDecision decision, CancellationToken cancellationToken = default) {
            return AGUIHITLChatResponseUpdateStream.Create((writer, token) => ContinueCoreAsync(writer, decision, token), cancellationToken);
        }

        async Task StartCoreAsync(ChannelWriter<ChatResponseUpdate> writer, int? requestedQuantity, CancellationToken cancellationToken) {
            var process = AGUIHITLRepository.CreateProcess();

            await writer.WriteAsync(MoveToStage(process, PurchaseOrderStage.Requisition, "Loading the selected requisition."), cancellationToken).ConfigureAwait(false);
            var requisition = await LoadRequisitionAsync(cancellationToken).ConfigureAwait(false);

            await writer.WriteAsync(MoveToStage(process, PurchaseOrderStage.Vendor, $"{requisition.RequisitionId} loaded. Loading vendor."), cancellationToken).ConfigureAwait(false);
            var vendor = await LookupVendorAsync(requisition.VendorName, cancellationToken).ConfigureAwait(false);

            await writer.WriteAsync(MoveToStage(process, PurchaseOrderStage.Draft, "Creating purchase order draft."), cancellationToken).ConfigureAwait(false);
            var purchaseOrder = AGUIHITLRepository.CreateDraft(requisition, vendor, requestedQuantity);
            await writer.WriteAsync(MoveToStage(
                process,
                PurchaseOrderStage.Approval,
                $"Purchase order draft is ready for review: {FormatMoney(purchaseOrder.Total)} total.",
                PurchaseOrderProcessStatus.AwaitingApproval), cancellationToken).ConfigureAwait(false);

            await writer.WriteAsync(AGUIHITLWorkflowMessages.ApprovalRequest(process.Id, purchaseOrder), cancellationToken).ConfigureAwait(false);
        }

        async Task ContinueCoreAsync(ChannelWriter<ChatResponseUpdate> writer, ApprovalDecision decision, CancellationToken cancellationToken) {
            if(decision.PurchaseOrder == null) {
                await writer.WriteAsync(AGUIHITLWorkflowMessages.TextUpdate("The approval response did not include a purchase-order draft. No purchase order was issued."), cancellationToken).ConfigureAwait(false);
                return;
            }

            var purchaseOrder = decision.PurchaseOrder;
            var process = AGUIHITLRepository.CreateProcess(decision.PurchaseProcessId);

            if(IsRejected(decision)) {
                await writer.WriteAsync(MoveToStage(process, PurchaseOrderStage.Approval, "Purchase order draft rejected.", PurchaseOrderProcessStatus.Rejected), cancellationToken).ConfigureAwait(false);
                await writer.WriteAsync(AGUIHITLWorkflowMessages.TextUpdate("Purchase order draft rejected. No purchase order was issued."), cancellationToken).ConfigureAwait(false);
                return;
            }

            await writer.WriteAsync(MoveToStage(process, PurchaseOrderStage.Issue, "Issuing purchase order.", PurchaseOrderProcessStatus.Rechecking), cancellationToken).ConfigureAwait(false);
            var issued = await IssuePurchaseOrderAsync(purchaseOrder, cancellationToken).ConfigureAwait(false);
            await writer.WriteAsync(MoveToStage(process, PurchaseOrderStage.Issue, issued.Message ?? "Purchase order issued.", PurchaseOrderProcessStatus.Completed), cancellationToken).ConfigureAwait(false);
            await writer.WriteAsync(AGUIHITLWorkflowMessages.IssuedPurchaseOrder(issued), cancellationToken).ConfigureAwait(false);
        }

        // The delays emulate calls to external purchasing systems.
        async Task<Requisition> LoadRequisitionAsync(CancellationToken cancellationToken) {
            await Task.Delay(650, cancellationToken).ConfigureAwait(false);
            return repository.GetCurrentRequisition();
        }

        async Task<VendorInfo> LookupVendorAsync(string vendorName, CancellationToken cancellationToken) {
            await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
            return repository.LookupVendor(vendorName);
        }

        async Task<PurchaseOrder> IssuePurchaseOrderAsync(PurchaseOrder purchaseOrder, CancellationToken cancellationToken) {
            await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
            var line = purchaseOrder.Lines[0];
            return repository.CreatePurchaseOrder(
                purchaseOrder.VendorId,
                purchaseOrder.VendorName,
                purchaseOrder.Office,
                purchaseOrder.GlAccount,
                purchaseOrder.CostCenter,
                line.ProductId,
                line.Item,
                line.Quantity,
                line.UnitPrice,
                purchaseOrder.DeliveryEstimate);
        }

        static ChatResponseUpdate MoveToStage(PurchaseOrderProcess process, PurchaseOrderStage stage, string message,
            PurchaseOrderProcessStatus status = PurchaseOrderProcessStatus.Running) {
            process.Stage = stage;
            process.Status = status;
            process.Message = message;
            return AGUIHITLWorkflowMessages.ProcessUpdate(process);
        }

        static bool IsRejected(ApprovalDecision decision) {
            return !string.Equals(decision.Action, "approve", StringComparison.OrdinalIgnoreCase);
        }

        static string FormatMoney(decimal value) {
            return value.ToString("C", CultureInfo.GetCultureInfo("en-US"));
        }
    }
}
#End If
