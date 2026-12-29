using DInevora.Entities.Viewmodels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface IAdminDashboardService
    {
        Task<DashboardViewModel> GetDashboardAsync(int restaurantId);
    }
}
