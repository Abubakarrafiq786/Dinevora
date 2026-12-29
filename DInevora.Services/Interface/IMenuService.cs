using DInevora.Entities.Entities;
using DInevora.Entities.Viewmodels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface IMenuService
    {
        Task<MenuViewModel?> BuildMenuAsync(Guid qrToken, Guid? guestSessionId = null);
        Task<MenuItem?> GetItemAsync(Guid qrToken, int itemId);
    }
}
