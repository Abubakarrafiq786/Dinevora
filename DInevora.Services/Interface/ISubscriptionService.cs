using DInevora.Entities.Entities;
using DInevora.Entities.Viewmodels;
using Dinvora.Commons.Enumeration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface ISubscriptionService
    {
        Task<Subscription?> GetActiveAsync(int restaurantId);
        Task<bool> IsActiveAsync(int restaurantId);
        Task<SubscriptionViewModel?> GetViewModelAsync(int restaurantId);
        (int MaxTables, int RadiusMeters) GetPlanLimits(SubscriptionPlan plan);
        Task<bool> UpdateRadiusAsync(int restaurantId, int radiusMeters);
        Task<Subscription> CreateAsync(int restaurantId, SubscriptionPlan plan, int months = 1);
    }
}
