using Dineovra.DataAccess.Interface;
using DInevora.Entities.Entities;
using DInevora.Entities.Viewmodels;
using DInevora.Services.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Implementation
{
    public class GuestSessionService : IGuestSessionService
    {
        private readonly IUnitOfWork _uow;
        private readonly IGeofenceService _geo;

        public GuestSessionService(IUnitOfWork uow, IGeofenceService geo)
        {
            _uow = uow;
            _geo = geo;
        }

        public async Task<GuestSession> CreateOrGetAsync(int restaurantId, int tableId, Guid sessionId)
        {
            var existing = await _uow.GuestSessions.GetByTokenAsync(sessionId);
            if (existing != null)
            {
                existing.LastSeenAt = DateTime.UtcNow;
                _uow.GuestSessions.Update(existing);
                await _uow.SaveChangesAsync();
                return existing;
            }

            var session = new GuestSession
            {
                Id = sessionId == Guid.Empty ? Guid.NewGuid() : sessionId,
                RestaurantId = restaurantId,
                TableId = tableId,
                IsInsideRadius = true,
                CreatedAt = DateTime.UtcNow,
                LastSeenAt = DateTime.UtcNow
            };
            await _uow.GuestSessions.AddAsync(session);
            await _uow.SaveChangesAsync();
            return session;
        }

        public async Task<GuestSession?> PingAsync(LocationPingViewModel model)
        {
            var session = await _uow.GuestSessions.GetByTokenAsync(model.GuestSessionId);
            if (session == null) return null;

            var restaurant = await _uow.Restaurants.GetByIdAsync(session.RestaurantId);
            if (restaurant == null) return null;

            var inside = _geo.IsWithinRadius(
                model.Latitude, model.Longitude, restaurant);

            session.LastLatitude = model.Latitude;
            session.LastLongitude = model.Longitude;
            session.LastSeenAt = DateTime.UtcNow;

            if (inside)
            {
                session.IsInsideRadius = true;
                session.OutsideSince = null;   // reset timer
            }
            else
            {
                if (session.IsInsideRadius)
                {
                    // just crossed outside — start the clock
                    session.IsInsideRadius = false;
                    session.OutsideSince = DateTime.UtcNow;
                }
                // else: already outside, keep original OutsideSince
            }

            _uow.GuestSessions.Update(session);
            await _uow.SaveChangesAsync();
            return session;
        }

        public Task<GuestSession?> GetAsync(Guid sessionId) =>
            _uow.GuestSessions.GetByTokenAsync(sessionId);
    }
}
