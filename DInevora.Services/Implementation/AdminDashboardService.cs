using Dineovra.DataAccess.Interface;
using DInevora.Entities.Viewmodels;
using DInevora.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Implementation
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly IUnitOfWork _uow;
        private readonly ISubscriptionService _subs;

        public AdminDashboardService(IUnitOfWork uow, ISubscriptionService subs)
        {
            _uow = uow;
            _subs = subs;
        }

        public async Task<DashboardViewModel> GetDashboardAsync(int restaurantId)
        {
            var restaurant = await _uow.Restaurants.GetWithSubscriptionAsync(restaurantId);
            if (restaurant == null) return new DashboardViewModel();

            var tableCount = await _uow.RestaurantTables.CountActiveByRestaurantAsync(restaurantId);
            var menuCount = await _uow.MenuItems.CountByRestaurantAsync(restaurantId);
            var activeOrders = await _uow.Orders.GetActiveForKitchenAsync(restaurantId);
            var today = DateTime.UtcNow;
            var todayCount = await _uow.Orders.GetDailyOrderCountAsync(restaurantId, today);
            var todayTotal = await _uow.Orders.GetDailyTotalAsync(restaurantId, today);
            var recent = (await _uow.Orders.GetByRestaurantAsync(restaurantId, today.AddDays(-7), today))
                .Take(10).ToList();

            return new DashboardViewModel
            {
                RestaurantName = restaurant.Name,
                PlanName = restaurant.Subscription?.Plan.ToString() ?? "—",
                SubscriptionEndDate = restaurant.Subscription?.EndDate,
                SubscriptionActive = restaurant.Subscription?.IsCurrentlyActive ?? false,
                TableCount = tableCount,
                MenuItemCount = menuCount,
                ActiveOrderCount = activeOrders.Count,
                TodayOrderCount = todayCount,
                TodaySalesTotal = todayTotal,
                Currency = restaurant.Currency,
                RecentOrders = recent.Select(o => new RecentOrderViewModel
                {
                    OrderId = o.Id,
                    OrderNumber = o.OrderNumber,
                    TableNumber = o.Table?.TableNumber ?? "—",
                    Status = o.Status.ToString(),
                    Subtotal = o.Subtotal,
                    CreatedAt = o.CreatedAt
                }).ToList()
            };
        }
    }
}

