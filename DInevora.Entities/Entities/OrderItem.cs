using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DInevora.Entities.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; } = null!;

        // Snapshots so price changes don't alter past orders
        [Required, MaxLength(150)]
        public string ItemNameSnapshot { get; set; } = string.Empty;

        [Column(TypeName = "numeric(10,2)")]
        public decimal UnitPriceSnapshot { get; set; }

        public int Quantity { get; set; }

        [MaxLength(300)]
        public string? Notes { get; set; }

        [Column(TypeName = "numeric(10,2)")]
        public decimal LineTotal { get; set; }
    }
}
