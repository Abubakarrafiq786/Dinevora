using Dineovra.DataAccess.Interface;
using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface.IRepo
{
    public interface IMenuCategoryRepository : IGenericRepository<MenuCategory>
    {
        Task<IReadOnlyList<MenuCategory>> GetActiveByRestaurantAsync(int restaurantId);
        Task<IReadOnlyList<MenuCategory>> GetWithItemsAsync(int restaurantId);
        Task<MenuCategory?> GetWithItemAsync(int categoryId);
        Task<int> NextSortOrderAsync(int restaurantId);
    }
}
