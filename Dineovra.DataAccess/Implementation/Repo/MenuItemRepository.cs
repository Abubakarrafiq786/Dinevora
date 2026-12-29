using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation.Repo
{
    public class MenuItemRepository : GenericRepository<MenuItem>, IMenuItemRepository
    {
        public MenuItemRepository(DinevoraContext context) : base(context)
        {
        }
        public async Task<IReadOnlyList<MenuItem>> GetAvailableByRestaurantAsync(int restaurantId) =>
       await DbSet
           .Include(m => m.Category)
           .Where(m => m.RestaurantId == restaurantId && m.IsAvailable)
           .OrderBy(m => m.Category.SortOrder)
           .ThenBy(m => m.Name)
           .ToListAsync();

        public async Task<IReadOnlyList<MenuItem>> GetByCategoryAsync(int categoryId) =>
            await DbSet
                .Where(m => m.CategoryId == categoryId)
                .OrderBy(m => m.Name)
                .ToListAsync();

        public async Task<MenuItem?> GetWithCategoryAsync(int menuItemId) =>
            await DbSet
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.Id == menuItemId);

        public async Task<IReadOnlyList<MenuItem>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var idList = ids.Distinct().ToList();
            return await DbSet
                .Where(m => idList.Contains(m.Id))
                .ToListAsync();
        }

        public async Task<int> CountByRestaurantAsync(int restaurantId) =>
            await DbSet.CountAsync(m => m.RestaurantId == restaurantId);
    }
}
