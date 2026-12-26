using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Entities
{
    public class GuestSession
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        public int TableId { get; set; }
        public RestaurantTable Table { get; set; } = null!;

        public double? LastLatitude { get; set; }
        public double? LastLongitude { get; set; }

        public bool IsInsideRadius { get; set; } = true;
        public DateTime? OutsideSince { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastSeenAt { get; set; } = DateTime.UtcNow;
    }
}
