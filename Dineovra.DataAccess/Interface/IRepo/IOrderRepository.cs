using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface.IRepo
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> GetWithItemsAsync(int orderId);
        Task<Order?> GetWithItemsAndTableAsync(int orderId);
        Task<IReadOnlyList<Order>> GetActiveForKitchenAsync(int restaurantId);
        Task<IReadOnlyList<Order>> GetByGuestSessionAsync(Guid guestSessionId);
        Task<IReadOnlyList<Order>> GetOrdersToCancelByRadiusAsync(int restaurantId, DateTime cutoffUtc);
        Task<IReadOnlyList<Order>> GetByRestaurantAsync(int restaurantId, DateTime? from = null, DateTime? to = null);
        Task<Order?> GetByOrderNumberAsync(string orderNumber);
        Task<string> GenerateOrderNumberAsync();
        Task<decimal> GetDailyTotalAsync(int restaurantId, DateTime dateUtc);
        Task<int> GetDailyOrderCountAsync(int restaurantId, DateTime dateUtc);
    }
}
