using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class OrderConfirmationViewModel
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int TableNumber { get; set; }
        public decimal Subtotal { get; set; }
        public string Currency { get; set; } = "USD";
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int EstimatedMinutes { get; set; } = 15;
        public IReadOnlyList<OrderLineViewModel> Items { get; set; }
            = Array.Empty<OrderLineViewModel>();
    }
}
