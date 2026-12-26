using Dinvora.Commons.Enumeration;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DInevora.Entities.Entities
{
    public class Subscription
    {
        public int Id { get; set; }

        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        public SubscriptionPlan Plan { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddMonths(1);

        public bool IsActive { get; set; } = true;

        [MaxLength(120)]
        public string? PaymentReference { get; set; }

        // Derived from plan; stored for fast checks
        public int MaxTables { get; set; }
        public int AllowedRadiusMeters { get; set; }

        public bool IsCurrentlyActive =>
            IsActive && EndDate > DateTime.UtcNow;
    }
}
