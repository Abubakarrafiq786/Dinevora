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
        private IGenericRepository<Restaurant>? _restaurants;
        private IGenericRepository<Subscription>? _subscriptions;
        private IGenericRepository<MenuCategory>? _menuCategories;
        private IGenericRepository<MenuItem>? _menuItems;
        private IGenericRepository<OrderItem>? _orderItems;
        private IGenericRepository<Payment>? _payments;

        private IRestaurantTableRepository? _restaurantTables;
        private IOrderRepository? _orders;
        private IGuestSessionRepository? _guestSessions;

        private IDbContextTransaction? _currentTransaction;

        public UnitOfWork(DinevoraContext context) => _context = context;

        // ---------- Generic repositories ----------

        public IGenericRepository<Restaurant> Restaurants =>
            _restaurants ??= new GenericRepository<Restaurant>(_context);

        public IGenericRepository<Subscription> Subscriptions =>
            _subscriptions ??= new GenericRepository<Subscription>(_context);

        public IGenericRepository<MenuCategory> MenuCategories =>
            _menuCategories ??= new GenericRepository<MenuCategory>(_context);

        public IGenericRepository<MenuItem> MenuItems =>
            _menuItems ??= new GenericRepository<MenuItem>(_context);

        public IGenericRepository<OrderItem> OrderItems =>
            _orderItems ??= new GenericRepository<OrderItem>(_context);

        public IGenericRepository<Payment> Payments =>
            _payments ??= new GenericRepository<Payment>(_context);

        // ---------- Specific repositories ----------

        public IRestaurantTableRepository RestaurantTables =>
            _restaurantTables ??= new RestaurantTableRepository(_context);

        public IOrderRepository Orders =>
            _orders ??= new OrderRepository(_context);

        public IGuestSessionRepository GuestSessions =>
            _guestSessions ??= new GuestSessionRepository(_context);

        // ---------- Persistence ----------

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
