using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation.Repo
{
    public class OrderItemRepository : GenericRepository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(DinevoraContext context) : base(context) { }
        public async Task<IReadOnlyList<OrderItem>> GetByOrderAsync(int orderId) =>
       await DbSet
           .Where(i => i.OrderId == orderId)
           .ToListAsync();
    }
}
