using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DInevora.Entities.Entities
{
    public class RestaurantTable
    {
        public int Id { get; set; }

        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        [Required, MaxLength(20)]
        public string TableNumber { get; set; } = string.Empty;

        // Random, unguessable token used in QR URL
        public Guid QrToken { get; set; } = Guid.NewGuid();

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
