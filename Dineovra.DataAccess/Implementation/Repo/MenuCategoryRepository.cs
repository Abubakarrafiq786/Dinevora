using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation.Repo
{
    public class MenuCategoryRepository : GenericRepository<MenuCategory>, IMenuCategoryRepository
    {
        public MenuCategoryRepository(DinevoraContext context) : base(context)
        {
        }
        public async Task<IReadOnlyList<MenuCategory>> GetActiveByRestaurantAsync(int restaurantId) =>
        await DbSet
            .Where(c => c.RestaurantId == restaurantId && c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        public async Task<IReadOnlyList<MenuCategory>> GetWithItemsAsync(int restaurantId) =>
            await DbSet
                .Include(c => c.Items)
                .Where(c => c.RestaurantId == restaurantId)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

        public async Task<MenuCategory?> GetWithItemAsync(int categoryId) =>
            await DbSet
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == categoryId);

        public async Task<int> NextSortOrderAsync(int restaurantId)
        {
            var max = await DbSet
                .Where(c => c.RestaurantId == restaurantId)
                .MaxAsync(c => (int?)c.SortOrder);
            return (max ?? -1) + 1;
        }
    }
}
