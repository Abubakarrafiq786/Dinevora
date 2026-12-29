using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface.IRepo
{
    public interface IOrderItemRepository : IGenericRepository<OrderItem>   
    {
        Task<IReadOnlyList<OrderItem>> GetByOrderAsync(int orderId);
    }
}
