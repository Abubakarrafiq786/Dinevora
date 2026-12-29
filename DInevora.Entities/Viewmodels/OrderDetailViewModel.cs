using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class OrderDetailViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string TableNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public string? Notes { get; set; }
        public string? CancellationReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public IReadOnlyList<OrderLineViewModel> Items { get; set; }
            = Array.Empty<OrderLineViewModel>();
    }
}
