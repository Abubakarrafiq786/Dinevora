using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Dinvora.Commons.Enumeration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation.Repo
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(DinevoraContext context) : base(context) { }

        public async Task<Order?> GetWithItemsAsync(int orderId) =>
            await DbSet
                .Include(o => o.Items)
                .Include(o => o.Table)
                .FirstOrDefaultAsync(o => o.Id == orderId);

        public async Task<IReadOnlyList<Order>> GetActiveForKitchenAsync(int restaurantId) =>
            await DbSet
                .Include(o => o.Items)
                .Include(o => o.Table)
                .Where(o => o.RestaurantId == restaurantId &&
                            (o.Status == OrderStatus.New ||
                             o.Status == OrderStatus.Accepted ||
                             o.Status == OrderStatus.Preparing ||
                             o.Status == OrderStatus.Ready))
                .OrderBy(o => o.CreatedAt)
                .ToListAsync();

        public async Task<IReadOnlyList<Order>> GetByGuestSessionAsync(Guid guestSessionId) =>
            await DbSet
                .Include(o => o.Items)
                .Where(o => o.GuestSessionId == guestSessionId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

        public async Task<IReadOnlyList<Order>> GetOrdersToCancelByRadiusAsync(
            int restaurantId, DateTime cutoffUtc) =>
            await DbSet
                .Where(o => o.RestaurantId == restaurantId &&
                            (o.Status == OrderStatus.New ||
                             o.Status == OrderStatus.Accepted) &&
                            Context.GuestSessions.Any(s =>
                                s.Id == o.GuestSessionId &&
                                !s.IsInsideRadius &&
                                s.OutsideSince != null &&
                                s.OutsideSince < cutoffUtc))
                .ToListAsync();

        public async Task<string> GenerateOrderNumberAsync()
        {
            // Simple, collision-resistant generator.
            // For high volume, use a DB sequence instead.
            var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
            var randomPart = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
            return await Task.FromResult($"ORD-{datePart}-{randomPart}");
        }
    }
}
