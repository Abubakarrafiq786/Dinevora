using Dineovra.DataAccess.Interface;
using DInevora.Entities.Entities;
using DInevora.Entities.Viewmodels;
using DInevora.Services.Interface;
using Dinvora.Commons.Enumeration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Implementation
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly IUnitOfWork _uow;
        public SubscriptionService(IUnitOfWork uow) => _uow = uow;

        public Task<Subscription?> GetActiveAsync(int restaurantId) =>
            _uow.Subscriptions.GetActiveByRestaurantAsync(restaurantId);

        public Task<bool> IsActiveAsync(int restaurantId) =>
            _uow.Subscriptions.HasActiveSubscriptionAsync(restaurantId);

        public async Task<SubscriptionViewModel?> GetViewModelAsync(int restaurantId)
        {
            var sub = await _uow.Subscriptions.GetActiveByRestaurantAsync(restaurantId);
            if (sub == null) return null;

            var now = DateTime.UtcNow;
            return new SubscriptionViewModel
            {
                PlanName = sub.Plan.ToString(),
                PlanCode = (int)sub.Plan,
                StartDate = sub.StartDate,
                EndDate = sub.EndDate,
                IsActive = sub.IsActive,
                IsExpired = sub.EndDate <= now,
                DaysRemaining = Math.Max(0, (int)(sub.EndDate - now).TotalDays),
                MaxTables = sub.MaxTables,
                AllowedRadiusMeters = sub.AllowedRadiusMeters,
                PaymentReference = sub.PaymentReference
            };
        }

        public (int MaxTables, int RadiusMeters) GetPlanLimits(SubscriptionPlan plan) =>
            plan switch
            {
                SubscriptionPlan.Starter => (10, 30),
                SubscriptionPlan.Growth => (30, 50),
                SubscriptionPlan.Pro => (int.MaxValue, 100),
                _ => (10, 30)
            };

        public async Task<bool> UpdateRadiusAsync(int restaurantId, int radiusMeters)
        {
            var restaurant = await _uow.Restaurants.GetWithSubscriptionAsync(restaurantId);
            if (restaurant?.Subscription == null) return false;
            if (!restaurant.Subscription.IsCurrentlyActive) return false;
            if (radiusMeters > restaurant.Subscription.AllowedRadiusMeters) return false;
            if (radiusMeters < 5) return false;

            restaurant.RadiusMeters = radiusMeters;
            restaurant.UpdatedAt = DateTime.UtcNow;
            _uow.Restaurants.Update(restaurant);
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<Subscription> CreateAsync(int restaurantId, SubscriptionPlan plan, int months = 1)
        {
            var limits = GetPlanLimits(plan);
            var sub = new Subscription
            {
                RestaurantId = restaurantId,
                Plan = plan,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(months),
                IsActive = true,
                MaxTables = limits.MaxTables,
                AllowedRadiusMeters = limits.RadiusMeters
            };
            await _uow.Subscriptions.AddAsync(sub);
            await _uow.SaveChangesAsync();
            return sub;
        }
    }
}
