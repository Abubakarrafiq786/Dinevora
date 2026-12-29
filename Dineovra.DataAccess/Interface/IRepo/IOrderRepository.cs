using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface.IRepo
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<Order?> GetWithItemsAsync(int orderId);
        Task<IReadOnlyList<Order>> GetActiveForKitchenAsync(int restaurantId);
        Task<IReadOnlyList<Order>> GetByGuestSessionAsync(Guid guestSessionId);
        Task<IReadOnlyList<Order>> GetOrdersToCancelByRadiusAsync(
            int restaurantId, DateTime cutoffUtc);
        Task<string> GenerateOrderNumberAsync();
    }
}
