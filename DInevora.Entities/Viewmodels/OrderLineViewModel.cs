using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class OrderLineViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Notes { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
