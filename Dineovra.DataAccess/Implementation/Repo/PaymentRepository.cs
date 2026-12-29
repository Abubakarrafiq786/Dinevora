using Dineovra.DataAccess.Interface.IRepo;
using DInevora.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Implementation.Repo
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(DinevoraContext context) : base(context) { }
        public async Task<Payment?> GetByOrderAsync(int orderId) =>
            await DbSet.FirstOrDefaultAsync(p => p.OrderId == orderId);


    }
}
