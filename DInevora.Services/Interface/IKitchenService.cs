using DInevora.Entities.Viewmodels;
using Dinvora.Commons.Enumeration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface IKitchenService
    {
        Task<KitchenBoardViewModel> GetBoardAsync(int restaurantId);
        Task<bool> UpdateStatusAsync(int orderId, OrderStatus newStatus, int restaurantId);
    }
}
