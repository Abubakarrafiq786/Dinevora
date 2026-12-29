using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation.Repo
{
    public class RestaurantTableRepository : GenericRepository<RestaurantTable>, IRestaurantTableRepository
    {
        public RestaurantTableRepository(DinevoraContext context) : base(context) { }

        public async Task<RestaurantTable?> GetByQrTokenAsync(Guid token) =>
            await DbSet
                .Include(t => t.Restaurant)
                .FirstOrDefaultAsync(t => t.QrToken == token && t.IsActive);

        public async Task<RestaurantTable?> GetWithRestaurantAndSubscriptionAsync(Guid token) =>
            await DbSet
                .Include(t => t.Restaurant)
                    .ThenInclude(r => r.Subscription)
                .FirstOrDefaultAsync(t => t.QrToken == token && t.IsActive);

        public async Task<bool> TableNumberExistsAsync(
            int restaurantId, string tableNumber, int? excludeId = null) =>
            await DbSet.AnyAsync(t =>
                t.RestaurantId == restaurantId &&
                t.TableNumber == tableNumber &&
                (excludeId == null || t.Id != excludeId));
    }
}
