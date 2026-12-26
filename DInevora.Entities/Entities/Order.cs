using Dinvora.Commons.Enumeration;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DInevora.Entities.Entities
{
    public class Order
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string OrderNumber { get; set; } = string.Empty;

        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        public int TableId { get; set; }
        public RestaurantTable Table { get; set; } = null!;

        // Guest identity for radius tracking
        public Guid GuestSessionId { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.New;

        [Column(TypeName = "numeric(10,2)")]
        public decimal Subtotal { get; set; }

        public string? Notes { get; set; }

        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        public CancellationReason? CancellationReason { get; set; }

        // Last known guest coordinates at order time
        public double? GuestLatitude { get; set; }
        public double? GuestLongitude { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public Payment? Payment { get; set; }
    }
}
