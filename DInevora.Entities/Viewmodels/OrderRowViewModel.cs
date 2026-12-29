using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class OrderRowViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string TableNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
