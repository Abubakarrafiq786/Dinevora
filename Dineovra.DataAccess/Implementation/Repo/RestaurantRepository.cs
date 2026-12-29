using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation.Repo
{
    public class RestaurantRepository : GenericRepository<Restaurant>, IRestaurantRepository
    {
        public RestaurantRepository(DinevoraContext context) : base(context)
        {
        }
        public async Task<Restaurant?> GetBySlugAsync(string slug) =>
       await DbSet.FirstOrDefaultAsync(r => r.Slug == slug);

        public async Task<Restaurant?> GetWithSubscriptionAsync(int restaurantId) =>
            await DbSet
                .Include(r => r.Subscription)
                .FirstOrDefaultAsync(r => r.Id == restaurantId);

        public async Task<Restaurant?> GetWithSubscriptionBySlugAsync(string slug) =>
            await DbSet
                .Include(r => r.Subscription)
                .FirstOrDefaultAsync(r => r.Slug == slug);

        public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null) =>
            await DbSet.AnyAsync(r =>
                r.Slug == slug &&
                (excludeId == null || r.Id != excludeId));

        public async Task<IReadOnlyList<Restaurant>> GetActiveWithSubscriptionAsync() =>
            await DbSet
                .Include(r => r.Subscription)
                .Where(r => r.IsActive)
                .OrderBy(r => r.Name)
                .ToListAsync();
    }
}
