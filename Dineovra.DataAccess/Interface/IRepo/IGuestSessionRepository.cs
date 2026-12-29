using DInevora.Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dineovra.DataAccess.Interface.IRepo
{
    public interface IGuestSessionRepository : IGenericRepository<GuestSession>
    {
        Task<GuestSession?> GetByTokenAsync(Guid sessionId);
        Task<IReadOnlyList<GuestSession>> GetStaleOutsideSessionsAsync(DateTime cutoffUtc);
        Task<IReadOnlyList<GuestSession>> GetByRestaurantAsync(int restaurantId);
    }
}
