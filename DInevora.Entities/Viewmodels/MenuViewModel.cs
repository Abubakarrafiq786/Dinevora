using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class MenuViewModel
    {
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public string Currency { get; set; } = "USD";

        public int TableId { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public Guid QrToken { get; set; }

        public double RestaurantLatitude { get; set; }
        public double RestaurantLongitude { get; set; }
        public int RadiusMeters { get; set; }

        public Guid GuestSessionId { get; set; }

        public IReadOnlyList<MenuCategoryViewModel> Categories { get; set; }
            = Array.Empty<MenuCategoryViewModel>();

        public bool IsInsideRadius { get; set; } = true;
        public AlertViewModel? Alert { get; set; }
    }
}
