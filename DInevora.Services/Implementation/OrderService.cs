using Dineovra.DataAccess.Interface;
using DInevora.Entities.Entities;
using DInevora.Entities.Viewmodels;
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

        public async Task<Order> CreateOrderAsync(PlaceOrderViewModel model)
        {
            var restaurant = await _uow.Restaurants.GetByIdAsync(model.RestaurantId)
                ?? throw new InvalidOperationException("Restaurant not found.");

            if (!_geo.IsWithinRadius(
                    model.GuestLatitude, model.GuestLongitude, restaurant))
                throw new InvalidOperationException("Guest is outside the restaurant radius.");

            var itemIds = model.Items.Select(i => i.MenuItemId).Distinct().ToList();
            var menuItems = (await _uow.MenuItems.GetByIdsAsync(itemIds))
                .ToDictionary(m => m.Id);

            if (menuItems.Count != itemIds.Count)
                throw new InvalidOperationException("One or more menu items are invalid.");

            foreach (var input in model.Items)
            {
                var mi = menuItems[input.MenuItemId];
                if (!mi.IsAvailable)
                    throw new InvalidOperationException($"'{mi.Name}' is not available.");
                if (input.Quantity <= 0)
                    throw new InvalidOperationException("Quantity must be greater than zero.");
            }

            var order = new Order
            {
                OrderNumber = await _uow.Orders.GenerateOrderNumberAsync(),
                RestaurantId = model.RestaurantId,
                TableId = model.TableId,
                GuestSessionId = model.GuestSessionId,
                Status = OrderStatus.New,
                PaymentMethod = (PaymentMethod)model.PaymentMethod,
                PaymentStatus = PaymentStatus.Pending,
                GuestLatitude = model.GuestLatitude,
                GuestLongitude = model.GuestLongitude,
                Notes = model.Notes,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var input in model.Items)
            {
                var mi = menuItems[input.MenuItemId];
                order.Items.Add(new OrderItem
                {
                    MenuItemId = mi.Id,
                    ItemNameSnapshot = mi.Name,
                    UnitPriceSnapshot = mi.Price,
                    Quantity = input.Quantity,
                    Notes = input.Notes,
                    LineTotal = mi.Price * input.Quantity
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

        public async Task<OrderTrackingViewModel?> GetTrackingAsync(int orderId, Guid guestSessionId)
        {
            var order = await _uow.Orders.GetWithItemsAndTableAsync(orderId);
            if (order == null || order.GuestSessionId != guestSessionId) return null;

            var timeline = BuildTimeline(order.Status);

            return new OrderTrackingViewModel
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                TableNumber = int.TryParse(order.Table.TableNumber, out var n) ? n : 0,
                Status = order.Status.ToString(),
                StatusCode = (int)order.Status,
                CancellationReason = order.CancellationReason?.ToString(),
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                Subtotal = order.Subtotal,
                Currency = "USD",
                Items = order.Items.Select(i => new OrderLineViewModel
                {
                    Name = i.ItemNameSnapshot,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPriceSnapshot,
                    Notes = i.Notes
                }).ToList(),
                Timeline = timeline
            };
        }

        public async Task<OrderConfirmationViewModel?> GetConfirmationAsync(int orderId, Guid guestSessionId)
        {
            var order = await _uow.Orders.GetWithItemsAndTableAsync(orderId);
            if (order == null || order.GuestSessionId != guestSessionId) return null;

            return new OrderConfirmationViewModel
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                TableNumber = int.TryParse(order.Table.TableNumber, out var n) ? n : 0,
                Subtotal = order.Subtotal,
                Currency = "USD",
                PaymentMethod = order.PaymentMethod.ToString(),
                PaymentStatus = order.PaymentStatus.ToString(),
                CreatedAt = order.CreatedAt,
                EstimatedMinutes = 15,
                Items = order.Items.Select(i => new OrderLineViewModel
                {
                    Name = i.ItemNameSnapshot,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPriceSnapshot,
                    Notes = i.Notes
                }).ToList()
            };
        }

        private static List<OrderStatusStepViewModel> BuildTimeline(OrderStatus current)
        {
            var steps = new (string Label, OrderStatus Status)[]
            {
            ("Order placed", OrderStatus.New),
            ("Accepted",     OrderStatus.Accepted),
            ("Preparing",    OrderStatus.Preparing),
            ("Ready",        OrderStatus.Ready),
            ("Served",       OrderStatus.Served),
            ("Completed",    OrderStatus.Completed)
            };
            var currentCode = (int)current;
            return steps.Select(s => new OrderStatusStepViewModel
            {
                Label = s.Label,
                Code = (int)s.Status,
                IsCompleted = (int)s.Status < currentCode,
                IsCurrent = (int)s.Status == currentCode
            }).ToList();
        }
    }
}
