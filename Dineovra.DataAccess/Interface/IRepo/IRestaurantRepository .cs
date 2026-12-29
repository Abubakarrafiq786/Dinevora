using Dineovra.DataAccess.Implementation;
using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface.IRepo
{
    public interface IRestaurantRepository : IGenericRepository<Restaurant>
    {
        Task<Restaurant?> GetBySlugAsync(string slug);
        Task<Restaurant?> GetWithSubscriptionAsync(int restaurantId);
        Task<Restaurant?> GetWithSubscriptionBySlugAsync(string slug);
        Task<bool> SlugExistsAsync(string slug, int? excludeId = null);
        Task<IReadOnlyList<Restaurant>> GetActiveWithSubscriptionAsync();
    }
}
