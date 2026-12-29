using Dineovra.DataAccess.Interface;
using DInevora.Entities.Entities;
using Dinvora.Commons.Enumeration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface IOrderService
    {
        public Task<Order> CreateOrderAsync(
            int restaurantId,
            int tableId,
            Guid guestSessionId,
            double guestLat,
            double guestLon,
            IEnumerable<(int MenuItemId, int Quantity, string? Notes)> items,
            PaymentMethod paymentMethod,
            string? notes);
    }
}
