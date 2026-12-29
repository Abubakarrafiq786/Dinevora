using Dineovra.DataAccess.Interface;
using DInevora.Entities.Entities;
using DInevora.Services.Interface;
using Dinvora.Commons.Enumeration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Implementation
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;
        private readonly IGeofenceService _geo;

        public OrderService(IUnitOfWork uow, IGeofenceService geo)
        {
            _uow = uow;
            _geo = geo;
        }

        public async Task<Order> CreateOrderAsync(
            int restaurantId,
            int tableId,
            Guid guestSessionId,
            double guestLat,
            double guestLon,
            IEnumerable<(int MenuItemId, int Quantity, string? Notes)> items,
            PaymentMethod paymentMethod,
            string? notes)
        {
            var restaurant = await _uow.Restaurants.GetByIdAsync(restaurantId)
                ?? throw new InvalidOperationException("Restaurant not found.");

            if (!_geo.IsWithinRadius(guestLat, guestLon, restaurant))
                throw new InvalidOperationException("Guest is outside the restaurant radius.");

            var itemIds = items.Select(i => i.MenuItemId).Distinct().ToList();
            var menuItems = (await _uow.MenuItems
                    .FindAsync(m => m.RestaurantId == restaurantId && itemIds.Contains(m.Id)))
                .ToDictionary(m => m.Id);

            if (menuItems.Count != itemIds.Count)
                throw new InvalidOperationException("One or more menu items are invalid.");

            foreach (var item in items)
            {
                if (!menuItems[item.MenuItemId].IsAvailable)
                    throw new InvalidOperationException(
                        $"Item '{menuItems[item.MenuItemId].Name}' is not available.");
                if (item.Quantity <= 0)
                    throw new InvalidOperationException("Quantity must be greater than zero.");
            }

            var order = new Order
            {
                OrderNumber = await _uow.Orders.GenerateOrderNumberAsync(),
                RestaurantId = restaurantId,
                TableId = tableId,
                GuestSessionId = guestSessionId,
                Status = OrderStatus.New,
                PaymentMethod = paymentMethod,
                PaymentStatus = PaymentStatus.Pending,
                GuestLatitude = guestLat,
                GuestLongitude = guestLon,
                Notes = notes,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var item in items)
            {
                var mi = menuItems[item.MenuItemId];
                order.Items.Add(new OrderItem
                {
                    MenuItemId = mi.Id,
                    ItemNameSnapshot = mi.Name,
                    UnitPriceSnapshot = mi.Price,
                    Quantity = item.Quantity,
                    Notes = item.Notes,
                    LineTotal = mi.Price * item.Quantity
                });
            }

            order.Subtotal = order.Items.Sum(i => i.LineTotal);

            await _uow.BeginTransactionAsync();
            try
            {
                await _uow.Orders.AddAsync(order);
                await _uow.SaveChangesAsync();
                await _uow.CommitTransactionAsync();
            }
            catch
            {
                await _uow.RollbackTransactionAsync();
                throw;
            }

            return order;
        }
    }
}
