using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class OrderItemInputViewModel
    {
        [Required]
        public int MenuItemId { get; set; }

        [Range(1, 99)]
        public int Quantity { get; set; } = 1;

        [MaxLength(300)]
        public string? Notes { get; set; }
    }
    public enum PaymentMethodDto
    {
        Cash = 0,
        PayAtCounter = 1,
        Online = 2
    }
}
