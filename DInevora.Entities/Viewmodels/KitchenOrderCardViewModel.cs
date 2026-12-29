using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class KitchenOrderCardViewModel
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string TableNumber { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public string StatusLabel { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int ElapsedMinutes => (int)(DateTime.UtcNow - CreatedAt).TotalMinutes;
        public string? Notes { get; set; }
        public IReadOnlyList<KitchenOrderLineViewModel> Items { get; set; }
            = Array.Empty<KitchenOrderLineViewModel>();
    }
}
