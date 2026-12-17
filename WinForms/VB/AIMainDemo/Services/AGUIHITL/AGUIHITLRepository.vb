#If NET
using System;
using System.Collections.Generic;
using System.Threading;
using DevExpress.AI.Demos.Models;

namespace DevExpress.AI.Demos.Services.AGUIHITL {
    public class AGUIHITLRepository {
        public const decimal Budget = 18500.00m;

        int purchaseOrderSequence = 7390;

        public Requisition CurrentRequisition { get; } = new Requisition(
            "REQ-2026-0618",
            "LA",
            "Contoso Office Supplies",
            "DesktopLED 21",
            "P-0010",
            40,
            175.00m,
            "Support",
            "6400");

        public Requisition GetCurrentRequisition() => CurrentRequisition;

        public VendorInfo LookupVendor(string vendorName) =>
            new VendorInfo("V-2041", "Contoso Office Supplies", "15 business days");

        public PurchaseOrder CreatePurchaseOrder(string vendorId, string vendorName, string office, string glAccount, string costCenter,
            string productId, string item, int quantity, decimal unitPrice, string deliveryEstimate) {
            var poNumber = $"PO-{Interlocked.Increment(ref purchaseOrderSequence)}";
            var lines = new List<PurchaseOrderLine> {
                new PurchaseOrderLine {
                    ProductId = productId,
                    Item = item,
                    Quantity = quantity,
                    UnitPrice = unitPrice
                }
            };
            return new PurchaseOrder(vendorId, vendorName, office, glAccount, costCenter, deliveryEstimate, lines) {
                Number = poNumber,
                Message = $"{poNumber} was issued to {vendorName} for {quantity} x {item}."
            };
        }

        public static PurchaseOrderProcess CreateProcess(string processId = null) {
            return new PurchaseOrderProcess {
                Id = processId ?? $"po-flow-{Guid.NewGuid():N}",
                Status = PurchaseOrderProcessStatus.Running,
                Message = "Preparing purchase order.",
                Stage = PurchaseOrderStage.Requisition
            };
        }

        // The requested quantity overrides the requisition quantity when the user states it in the request.
        public static PurchaseOrder CreateDraft(Requisition requisition, VendorInfo vendor, int? requestedQuantity = null) {
            var lines = new List<PurchaseOrderLine> {
                new PurchaseOrderLine {
                    ProductId = requisition.ProductId,
                    Item = requisition.Item,
                    Quantity = requestedQuantity > 0 ? requestedQuantity.Value : requisition.Quantity,
                    UnitPrice = requisition.UnitPrice
                }
            };
            return new PurchaseOrder(vendor.VendorId, vendor.VendorName, requisition.Office, requisition.GlAccount,
                requisition.CostCenter, vendor.DeliveryEstimate, lines);
        }
    }
}
#End If
