using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        // Generic repositories for simple entities
        IRestaurantRepository Restaurants { get; }
        ISubscriptionRepository Subscriptions { get; }
        IRestaurantTableRepository RestaurantTables { get; }
        IMenuCategoryRepository MenuCategories { get; }
        IMenuItemRepository MenuItems { get; }
        IOrderRepository Orders { get; }
        IOrderItemRepository OrderItems { get; }
        IPaymentRepository Payments { get; }
        IGuestSessionRepository GuestSessions { get; }

        // Persistence
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        // Transactions (optional but handy for order creation)
        Task<IDisposable> BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    
    }
}
