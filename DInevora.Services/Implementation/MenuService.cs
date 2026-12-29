using Dineovra.DataAccess.Interface;
using DInevora.Entities.Entities;
using DInevora.Entities.Viewmodels;
using DInevora.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Implementation
{
    public class MenuService : IMenuService
    {
        private readonly IUnitOfWork _uow;
        private readonly IGuestSessionService _sessions;

        public MenuService(IUnitOfWork uow, IGuestSessionService sessions)
        {
            _uow = uow;
            _sessions = sessions;
        }

        public async Task<MenuViewModel?> BuildMenuAsync(Guid qrToken, Guid? guestSessionId = null)
        {
            var table = await _uow.RestaurantTables.GetWithRestaurantAndSubscriptionAsync(qrToken);
            if (table?.Restaurant == null) return null;

            var restaurant = table.Restaurant;
            var sessionId = guestSessionId ?? Guid.NewGuid();
            await _sessions.CreateOrGetAsync(restaurant.Id, table.Id, sessionId);

            var categories = await _uow.MenuCategories.GetActiveByRestaurantAsync(restaurant.Id);
            var items = await _uow.MenuItems.GetAvailableByRestaurantAsync(restaurant.Id);

            var itemsByCategory = items.GroupBy(i => i.CategoryId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var categoryVms = categories.Select(c => new MenuCategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                SortOrder = c.SortOrder,
                Items = (itemsByCategory.TryGetValue(c.Id, out var list) ? list : new List<MenuItem>())
                    .Select(i => new MenuItemViewModel
                    {
                        Id = i.Id,
                        Name = i.Name,
                        Description = i.Description,
                        Price = i.Price,
                        ImageUrl = i.ImageUrl,
                        IsAvailable = i.IsAvailable,
                        CategoryId = i.CategoryId
                    }).ToList()
            }).ToList();

            return new MenuViewModel
            {
                RestaurantId = restaurant.Id,
                RestaurantName = restaurant.Name,
                Currency = restaurant.Currency,
                TableId = table.Id,
                TableNumber = table.TableNumber,
                QrToken = table.QrToken,
                RestaurantLatitude = restaurant.Latitude,
                RestaurantLongitude = restaurant.Longitude,
                RadiusMeters = restaurant.RadiusMeters,
                GuestSessionId = sessionId,
                Categories = categoryVms,
                IsInsideRadius = true
            };
        }

        public async Task<MenuItem?> GetItemAsync(Guid qrToken, int itemId)
        {
            var table = await _uow.RestaurantTables.GetWithRestaurantAndSubscriptionAsync(qrToken);
            if (table?.Restaurant == null) return null;

            var item = await _uow.MenuItems.GetWithCategoryAsync(itemId);
            if (item == null || item.RestaurantId != table.RestaurantId) return null;
            return item;
        }
    }
}
