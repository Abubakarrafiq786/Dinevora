using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class PlaceOrderViewModel
    {
        [Required]
        public int RestaurantId { get; set; }

        [Required]
        public int TableId { get; set; }

        [Required]
        public Guid QrToken { get; set; }

        [Required]
        public Guid GuestSessionId { get; set; }

        [Range(-90, 90)]
        public double GuestLatitude { get; set; }

        [Range(-180, 180)]
        public double GuestLongitude { get; set; }

        [MaxLength(300)]
        public string? Notes { get; set; }

        public PaymentMethodDto PaymentMethod { get; set; } = PaymentMethodDto.Cash;

        public List<OrderItemInputViewModel> Items { get; set; } = new();
    }
}
