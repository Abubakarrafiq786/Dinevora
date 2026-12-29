using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class DashboardViewModel
    {
        public string RestaurantName { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
        public DateTime? SubscriptionEndDate { get; set; }
        public bool SubscriptionActive { get; set; }

        public int TableCount { get; set; }
        public int MenuItemCount { get; set; }
        public int ActiveOrderCount { get; set; }
        public int TodayOrderCount { get; set; }
        public decimal TodaySalesTotal { get; set; }
        public string Currency { get; set; } = "USD";

        public IReadOnlyList<RecentOrderViewModel> RecentOrders { get; set; }
            = Array.Empty<RecentOrderViewModel>();
    }
}
