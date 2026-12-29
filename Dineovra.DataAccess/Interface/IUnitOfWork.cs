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
        IGenericRepository<Restaurant> Restaurants { get; }
        IGenericRepository<Subscription> Subscriptions { get; }
        IGenericRepository<MenuCategory> MenuCategories { get; }
        IGenericRepository<MenuItem> MenuItems { get; }
        IGenericRepository<OrderItem> OrderItems { get; }
        IGenericRepository<Payment> Payments { get; }

        //// Specific repositories for entities with custom queries
        IRestaurantTableRepository RestaurantTables { get; }
        IOrderRepository Orders { get; }
        IGuestSessionRepository GuestSessions { get; }

        // Persistence
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        // Transactions (optional but handy for order creation)
        Task<IDisposable> BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    
    }
}
