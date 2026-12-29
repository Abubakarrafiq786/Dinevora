using Dineovra.DataAccess.Interface;
using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface.IRepo
{
    public interface IRestaurantTableRepository : IGenericRepository<RestaurantTable>
    {
        Task<RestaurantTable?> GetByQrTokenAsync(Guid token);
        Task<RestaurantTable?> GetWithRestaurantAndSubscriptionAsync(Guid token);
        Task<bool> TableNumberExistsAsync(int restaurantId, string tableNumber, int? excludeId = null);

        Task<IReadOnlyList<RestaurantTable>> GetByRestaurantAsync(int restaurantId);
        Task<int> CountActiveByRestaurantAsync(int restaurantId);
    }
}
