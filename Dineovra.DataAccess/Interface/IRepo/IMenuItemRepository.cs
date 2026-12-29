using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface.IRepo
{
    public interface IMenuItemRepository : IGenericRepository<MenuItem>
    {
        Task<IReadOnlyList<MenuItem>> GetAvailableByRestaurantAsync(int restaurantId);
        Task<IReadOnlyList<MenuItem>> GetByCategoryAsync(int categoryId);
        Task<MenuItem?> GetWithCategoryAsync(int menuItemId);
        Task<IReadOnlyList<MenuItem>> GetByIdsAsync(IEnumerable<int> ids);
        Task<int> CountByRestaurantAsync(int restaurantId);
    }
}
