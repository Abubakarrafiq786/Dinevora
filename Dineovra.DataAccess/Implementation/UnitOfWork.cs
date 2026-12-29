using Dineovra.DataAccess.Implementation.Repo;
using Dineovra.DataAccess.Interface;
using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly DinevoraContext _context;

        // Lazy-initialized repositories
        private IRestaurantRepository? _restaurants;
        private ISubscriptionRepository? _subscriptions;
        private IRestaurantTableRepository? _restaurantTables;
        private IMenuCategoryRepository? _menuCategories;
        private IMenuItemRepository? _menuItems;
        private IOrderRepository? _orders;
        private IOrderItemRepository? _orderItems;
        private IPaymentRepository? _payments;
        private IGuestSessionRepository? _guestSessions;

        private IDbContextTransaction? _currentTransaction;

        public UnitOfWork(DinevoraContext context) => _context = context;

        // ---------- Generic repositories ----------

        public IRestaurantRepository Restaurants =>
         _restaurants ??= new RestaurantRepository(_context);

        public ISubscriptionRepository Subscriptions =>
            _subscriptions ??= new SubscriptionRepository(_context);

        public IRestaurantTableRepository RestaurantTables =>
            _restaurantTables ??= new RestaurantTableRepository(_context);

        public IMenuCategoryRepository MenuCategories =>
            _menuCategories ??= new MenuCategoryRepository(_context);

        public IMenuItemRepository MenuItems =>
            _menuItems ??= new MenuItemRepository(_context);

        public IOrderRepository Orders =>
            _orders ??= new OrderRepository(_context);

        public IOrderItemRepository OrderItems =>
            _orderItems ??= new OrderItemRepository(_context);

        public IPaymentRepository Payments =>
            _payments ??= new PaymentRepository(_context);

        public IGuestSessionRepository GuestSessions =>
            _guestSessions ??= new GuestSessionRepository(_context);

        public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
            _context.SaveChangesAsync(ct);

        // ---------- Transactions ----------

        public async Task<IDisposable> BeginTransactionAsync()
        {
            if (_currentTransaction != null)
                throw new InvalidOperationException("A transaction is already in progress.");

            _currentTransaction = await _context.Database.BeginTransactionAsync();
            return _currentTransaction;
        }

        public async Task CommitTransactionAsync()
        {
            if (_currentTransaction == null)
                throw new InvalidOperationException("No active transaction to commit.");

            try
            {
                await _currentTransaction.CommitAsync();
            }
            finally
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_currentTransaction == null)
                throw new InvalidOperationException("No active transaction to rollback.");

            try
            {
                await _currentTransaction.RollbackAsync();
            }
            finally
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public void Dispose()
        {
            _currentTransaction?.Dispose();
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
