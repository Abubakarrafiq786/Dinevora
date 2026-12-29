using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class CartViewModel
    {
        public int RestaurantId { get; set; }
        public int TableId { get; set; }
        public Guid QrToken { get; set; }
        public Guid GuestSessionId { get; set; }
        public string Currency { get; set; } = "USD";

        public IReadOnlyList<CartLineViewModel> Lines { get; set; }
            = Array.Empty<CartLineViewModel>();

        public decimal Subtotal => Lines.Sum(l => l.LineTotal);
        public int TotalItems => Lines.Sum(l => l.Quantity);

        public bool IsInsideRadius { get; set; } = true;
        public int RadiusMeters { get; set; }
    }
}
