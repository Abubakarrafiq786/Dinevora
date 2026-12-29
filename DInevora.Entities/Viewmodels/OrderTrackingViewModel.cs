using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class OrderTrackingViewModel
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int TableNumber { get; set; }
        public string Status { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public string? CancellationReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public decimal Subtotal { get; set; }
        public string Currency { get; set; } = "USD";

        public IReadOnlyList<OrderLineViewModel> Items { get; set; }
            = Array.Empty<OrderLineViewModel>();

        public IReadOnlyList<OrderStatusStepViewModel> Timeline { get; set; }
            = Array.Empty<OrderStatusStepViewModel>();
    }
}
