using Dineovra.DataAccess.Interface;
using DInevora.Entities.Entities;
using DInevora.Entities.Viewmodels;
using Dinvora.Commons.Enumeration;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(PlaceOrderViewModel model);
        Task<OrderTrackingViewModel?> GetTrackingAsync(int orderId, Guid guestSessionId);
        Task<OrderConfirmationViewModel?> GetConfirmationAsync(int orderId, Guid guestSessionId);
    }
}
