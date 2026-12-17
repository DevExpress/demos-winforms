#If NET
using System;
using System.Collections.Generic;

namespace DevExpress.AI.Demos.Models {
    public sealed class OrderSummary {
        public OrderSummary(string orderId, string customer, string status, DateOnly orderDate, decimal total) {
            this.OrderId = orderId;
            this.Customer = customer;
            this.Status = status;
            this.OrderDate = orderDate;
            this.Total = total;
        }

        public string OrderId { get; }
        public string Customer { get; }
        public string Status { get; }
        public DateOnly OrderDate { get; }
        public decimal Total { get; }
    }

    public sealed class OrderDetails {
        public OrderDetails(string orderId, string customer, string status, string priority, DateOnly orderDate,
            DateOnly? estimatedDelivery, string shipTo, decimal total, string notes, IReadOnlyList<OrderLine> lines) {
            this.OrderId = orderId;
            this.Customer = customer;
            this.Status = status;
            this.Priority = priority;
            this.OrderDate = orderDate;
            this.EstimatedDelivery = estimatedDelivery;
            this.ShipTo = shipTo;
            this.Total = total;
            this.Notes = notes;
            this.Lines = lines;
        }

        public string OrderId { get; }
        public string Customer { get; }
        public string Status { get; }
        public string Priority { get; }
        public DateOnly OrderDate { get; }
        public DateOnly? EstimatedDelivery { get; }
        public string ShipTo { get; }
        public decimal Total { get; }
        public string Notes { get; }
        public IReadOnlyList<OrderLine> Lines { get; }
    }

    public sealed class OrderLine {
        public OrderLine(string productId, string product, int quantity, decimal unitPrice) {
            this.ProductId = productId;
            this.Product = product;
            this.Quantity = quantity;
            this.UnitPrice = unitPrice;
        }

        public string ProductId { get; }
        public string Product { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }
        public decimal Amount => Quantity * UnitPrice;
    }

    public sealed class DeletedOrderResult {
        public DeletedOrderResult(string orderId, OrderDetails order, bool deleted, string message) {
            this.OrderId = orderId;
            this.Order = order;
            this.Deleted = deleted;
            this.Message = message;
        }

        public string OrderId { get; }
        public OrderDetails Order { get; }
        public bool Deleted { get; }
        public string Message { get; }
    }
}
#End If
