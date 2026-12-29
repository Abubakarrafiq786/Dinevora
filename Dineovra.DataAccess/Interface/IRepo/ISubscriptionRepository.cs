using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface.IRepo
{
    public interface ISubscriptionRepository : IGenericRepository<Subscription>
    {
        Task<Subscription?> GetActiveByRestaurantAsync(int restaurantId);
        Task<IReadOnlyList<Subscription>> GetExpiringWithinDaysAsync(int days);
        Task<IReadOnlyList<Subscription>> GetExpiredAsync();
        Task<bool> HasActiveSubscriptionAsync(int restaurantId);
    }
}
