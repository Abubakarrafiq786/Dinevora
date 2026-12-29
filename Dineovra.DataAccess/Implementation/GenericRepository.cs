using Dineovra.DataAccess.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Dineovra.DataAccess.Implementation
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly DinevoraContext Context;
        protected readonly DbSet<T> DbSet;

        public GenericRepository(DinevoraContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        // ---------- Read ----------

        public virtual async Task<T?> GetByIdAsync(int id) =>
            await DbSet.FindAsync(id);

        public virtual async Task<T?> GetByIdAsync(Guid id) =>
            await DbSet.FindAsync(id);

        public virtual async Task<IReadOnlyList<T>> GetAllAsync() =>
            await DbSet.AsNoTracking().ToListAsync();

        public virtual async Task<IReadOnlyList<T>> FindAsync(
            Expression<Func<T, bool>> predicate) =>
            await DbSet.AsNoTracking().Where(predicate).ToListAsync();

        public virtual async Task<T?> FirstOrDefaultAsync(
            Expression<Func<T, bool>> predicate) =>
            await DbSet.AsNoTracking().FirstOrDefaultAsync(predicate);

        public virtual async Task<bool> AnyAsync(
            Expression<Func<T, bool>> predicate) =>
            await DbSet.AnyAsync(predicate);

        public virtual async Task<int> CountAsync(
            Expression<Func<T, bool>>? predicate = null) =>
            predicate == null
                ? await DbSet.CountAsync()
                : await DbSet.CountAsync(predicate);

        public virtual IQueryable<T> Query() => DbSet.AsQueryable();

        public virtual IQueryable<T> Query(
            Expression<Func<T, bool>> predicate) =>
            DbSet.Where(predicate);

        // ---------- Write ----------

        public virtual async Task AddAsync(T entity) =>
            await DbSet.AddAsync(entity);

        public virtual async Task AddRangeAsync(IEnumerable<T> entities) =>
            await DbSet.AddRangeAsync(entities);

        public virtual void Update(T entity) =>
            DbSet.Update(entity);

        public virtual void Remove(T entity) =>
            DbSet.Remove(entity);

        public virtual void RemoveRange(IEnumerable<T> entities) =>
            DbSet.RemoveRange(entities);
    }
}
