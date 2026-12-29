using DInevora.Entities.Viewmodels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Services.Interface
{
    public interface ICartService 
    {
        CartViewModel GetCart();
        void AddItem(MenuItemViewModel item, int quantity = 1, string? notes = null);
        void UpdateQuantity(int menuItemId, int quantity);
        void RemoveItem(int menuItemId);
        void Clear();
        void SetContext(int restaurantId, int tableId, Guid qrToken, Guid guestSessionId, string currency, int radiusMeters);
    }
}
