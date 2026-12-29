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
    public class KitchenService : IKitchenService
    {
        private readonly IUnitOfWork _uow;
        public KitchenService(IUnitOfWork uow) => _uow = uow;

        public async Task<KitchenBoardViewModel> GetBoardAsync(int restaurantId)
        {
            var restaurant = await _uow.Restaurants.GetByIdAsync(restaurantId);
            var orders = await _uow.Orders.GetActiveForKitchenAsync(restaurantId);

            KitchenOrderCardViewModel ToCard(Order o) => new()
            {
                OrderId = o.Id,
                OrderNumber = o.OrderNumber,
                TableNumber = o.Table?.TableNumber ?? "—",
                StatusCode = (int)o.Status,
                StatusLabel = o.Status.ToString(),
                CreatedAt = o.CreatedAt,
                Notes = o.Notes,
                Items = o.Items.Select(i => new KitchenOrderLineViewModel
                {
                    Name = i.ItemNameSnapshot,
                    Quantity = i.Quantity,
                    Notes = i.Notes
                }).ToList()
            };

            return new KitchenBoardViewModel
            {
                RestaurantId = restaurantId,
                RestaurantName = restaurant?.Name ?? "Restaurant",
                New = orders.Where(o => o.Status == OrderStatus.New).Select(ToCard).ToList(),
                Accepted = orders.Where(o => o.Status == OrderStatus.Accepted).Select(ToCard).ToList(),
                Preparing = orders.Where(o => o.Status == OrderStatus.Preparing).Select(ToCard).ToList(),
                Ready = orders.Where(o => o.Status == OrderStatus.Ready).Select(ToCard).ToList()
            };
        }

        public async Task<bool> UpdateStatusAsync(int orderId, OrderStatus newStatus, int restaurantId)
        {
            var order = await _uow.Orders.GetWithItemsAsync(orderId);
            if (order == null || order.RestaurantId != restaurantId) return false;

            var valid = (order.Status, newStatus) switch
            {
                (OrderStatus.New, OrderStatus.Accepted) => true,
                (OrderStatus.Accepted, OrderStatus.Preparing) => true,
                (OrderStatus.Preparing, OrderStatus.Ready) => true,
                (OrderStatus.Ready, OrderStatus.Served) => true,
                (OrderStatus.Served, OrderStatus.Completed) => true,
                _ => false
            };
            if (!valid) return false;

            order.Status = newStatus;
            order.UpdatedAt = DateTime.UtcNow;
            _uow.Orders.Update(order);
            await _uow.SaveChangesAsync();
            return true;
        }
    }
}
