using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation.Repo
{
    public class GuestSessionRepository : GenericRepository<GuestSession>, IGuestSessionRepository
    {
        public GuestSessionRepository(DinevoraContext context) : base(context) { }

        public async Task<GuestSession?> GetByTokenAsync(Guid sessionId) =>
        await DbSet.FirstOrDefaultAsync(s => s.Id == sessionId);

        public async Task<IReadOnlyList<GuestSession>> GetStaleOutsideSessionsAsync(
            DateTime cutoffUtc) =>
            await DbSet
                .Where(s => !s.IsInsideRadius &&
                            s.OutsideSince != null &&
                            s.OutsideSince < cutoffUtc)
                .ToListAsync();

        public async Task<IReadOnlyList<GuestSession>> GetByRestaurantAsync(int restaurantId) =>
            await DbSet
                .Where(s => s.RestaurantId == restaurantId)
                .OrderByDescending(s => s.LastSeenAt)
                .ToListAsync();
    }
}
