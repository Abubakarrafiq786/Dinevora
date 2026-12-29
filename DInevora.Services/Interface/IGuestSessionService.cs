using DInevora.Entities.Entities;
using DInevora.Entities.Viewmodels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface IGuestSessionService
    {
        Task<GuestSession> CreateOrGetAsync(int restaurantId, int tableId, Guid sessionId);
        Task<GuestSession?> PingAsync(LocationPingViewModel model);
        Task<GuestSession?> GetAsync(Guid sessionId);
    }
}
