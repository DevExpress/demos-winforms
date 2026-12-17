#If NET
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.AI;

namespace DevExpress.AI.Demos.Models {
    public sealed class PurchaseOrderLine {
        int quantityValue;

        public string ProductId { get; set; }
        public string Item { get; set; }
        public int Quantity {
            get => quantityValue;
            set => quantityValue = Math.Max(value, 1);
        }
        public decimal UnitPrice { get; set; }
        public decimal Amount => decimal.Round(Quantity * UnitPrice, 2);
    }

    public sealed class PurchaseOrder {
        public PurchaseOrder(string vendorId, string vendorName, string office, string glAccount, string costCenter,
            string deliveryEstimate, IReadOnlyList<PurchaseOrderLine> lines) {
            this.VendorId = vendorId;
            this.VendorName = vendorName;
            this.Office = office;
            this.GlAccount = glAccount;
            this.CostCenter = costCenter;
            this.DeliveryEstimate = deliveryEstimate;
            this.Lines = lines;
        }

        public string VendorId { get; }
        public string VendorName { get; }
        public string Office { get; }
        public string GlAccount { get; }
        public string CostCenter { get; }
        public string DeliveryEstimate { get; }
        public IReadOnlyList<PurchaseOrderLine> Lines { get; }
        public string Number { get; set; }
        public string Message { get; set; }
        public decimal Total => decimal.Round(Lines.Sum(line => line.Amount), 2);
    }

    public sealed class PurchaseOrderProcess {
        public string Id { get; set; } = string.Empty;
        public PurchaseOrderProcessStatus Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public PurchaseOrderStage Stage { get; set; }
    }

    public enum PurchaseOrderProcessStatus {
        Running,
        AwaitingApproval,
        Rechecking,
        Completed,
        Rejected,
        Failed
    }

    public enum PurchaseOrderStage {
        Requisition,
        Vendor,
        Draft,
        Approval,
        Issue
    }

    public sealed class PurchaseOrderApprovalRequest {
        public PurchaseOrderApprovalRequest(string purchaseProcessId, PurchaseOrder purchaseOrder) {
            this.PurchaseProcessId = purchaseProcessId;
            this.PurchaseOrder = purchaseOrder;
        }

        public string PurchaseProcessId { get; }
        public PurchaseOrder PurchaseOrder { get; }
    }

    public sealed class ApprovalDecision {
        public ApprovalDecision(string action, string purchaseProcessId, PurchaseOrder purchaseOrder) {
            this.Action = action;
            this.PurchaseProcessId = purchaseProcessId;
            this.PurchaseOrder = purchaseOrder;
        }

        public string Action { get; }
        public string PurchaseProcessId { get; }
        public PurchaseOrder PurchaseOrder { get; }
    }

    public sealed class Requisition {
        public Requisition(string requisitionId, string office, string vendorName, string item, string productId,
            int quantity, decimal unitPrice, string costCenter, string glAccount) {
            this.RequisitionId = requisitionId;
            this.Office = office;
            this.VendorName = vendorName;
            this.Item = item;
            this.ProductId = productId;
            this.Quantity = quantity;
            this.UnitPrice = unitPrice;
            this.CostCenter = costCenter;
            this.GlAccount = glAccount;
        }

        public string RequisitionId { get; }
        public string Office { get; }
        public string VendorName { get; }
        public string Item { get; }
        public string ProductId { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }
        public string CostCenter { get; }
        public string GlAccount { get; }
    }

    public sealed class VendorInfo {
        public VendorInfo(string vendorId, string vendorName, string deliveryEstimate) {
            this.VendorId = vendorId;
            this.VendorName = vendorName;
            this.DeliveryEstimate = deliveryEstimate;
        }

        public string VendorId { get; }
        public string VendorName { get; }
        public string DeliveryEstimate { get; }
    }

    // The client converts AG-UI activity snapshots and custom events into these contents.
    // The HITL message template renders them as the purchase order workflow UI.
    public sealed class OrderProcessContent : AIContent {
        public OrderProcessContent(PurchaseOrderProcess process) {
            this.Process = process;
        }

        public PurchaseOrderProcess Process { get; }
    }

    public sealed class IssuedOrderContent : AIContent {
        public IssuedOrderContent(PurchaseOrder purchaseOrder) {
            this.PurchaseOrder = purchaseOrder;
        }

        public PurchaseOrder PurchaseOrder { get; }
    }
}
#End If
