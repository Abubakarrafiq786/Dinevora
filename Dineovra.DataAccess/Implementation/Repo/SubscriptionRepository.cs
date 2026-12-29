using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation.Repo
{
    public class SubscriptionRepository : GenericRepository<Subscription>, ISubscriptionRepository
    {
        public SubscriptionRepository(DinevoraContext context) : base(context)
        {
        }
        public async Task<Subscription?> GetActiveByRestaurantAsync(int restaurantId) =>
        await DbSet.FirstOrDefaultAsync(s =>
            s.RestaurantId == restaurantId && s.IsActive);

        public async Task<IReadOnlyList<Subscription>> GetExpiringWithinDaysAsync(int days)
        {
            var cutoff = DateTime.UtcNow.AddDays(days);
            return await DbSet
                .Include(s => s.Restaurant)
                .Where(s => s.IsActive && s.EndDate > DateTime.UtcNow && s.EndDate <= cutoff)
                .OrderBy(s => s.EndDate)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Subscription>> GetExpiredAsync() =>
            await DbSet
                .Include(s => s.Restaurant)
                .Where(s => s.EndDate <= DateTime.UtcNow)
                .OrderByDescending(s => s.EndDate)
                .ToListAsync();

        public async Task<bool> HasActiveSubscriptionAsync(int restaurantId) =>
            await DbSet.AnyAsync(s =>
                s.RestaurantId == restaurantId &&
                s.IsActive &&
                s.EndDate > DateTime.UtcNow);
    }
}
