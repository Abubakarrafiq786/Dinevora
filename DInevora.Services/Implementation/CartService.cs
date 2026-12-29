using DInevora.Entities.Viewmodels;
using DInevora.Services.Interface;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace DInevora.Services.Implementation
{
    public class CartService : ICartService
    {
        private const string CartKey = "SR_CART";
        private readonly IHttpContextAccessor _http;

        public CartService(IHttpContextAccessor http) => _http = http;

        private ISession Session => _http.HttpContext!.Session;

        public CartViewModel GetCart()
        {
            //var json = "Session.GetString(CartKey)";
            var json = Session.GetString(CartKey);
            if (string.IsNullOrEmpty(json))
                return new CartViewModel();
            return JsonSerializer.Deserialize<CartViewModel>(json) ?? new CartViewModel();
        }

        private void Save(CartViewModel cart)=>
            Session.SetString(CartKey, JsonSerializer.Serialize(cart));

        public void SetContext(int restaurantId, int tableId, Guid qrToken,
            Guid guestSessionId, string currency, int radiusMeters)
        {
            var cart = GetCart();
            cart.RestaurantId = restaurantId;
            cart.TableId = tableId;
            cart.QrToken = qrToken;
            cart.GuestSessionId = guestSessionId;
            cart.Currency = currency;
            cart.RadiusMeters = radiusMeters;
            Save(cart);
        }

        public void AddItem(MenuItemViewModel item, int quantity = 1, string? notes = null)
        {
            var cart = GetCart();
            var lines = cart.Lines.ToList();
            var existing = lines.FirstOrDefault(l => l.MenuItemId == item.Id);
            if (existing != null)
                existing.Quantity += quantity;
            else
                lines.Add(new CartLineViewModel
                {
                    MenuItemId = item.Id,
                    Name = item.Name,
                    UnitPrice = item.Price,
                    Quantity = quantity,
                    Notes = notes,
                    IsAvailable = item.IsAvailable
                });

            cart.Lines = lines;
            Save(cart);
        }

        public void UpdateQuantity(int menuItemId, int quantity)
        {
            var cart = GetCart();
            var lines = cart.Lines.ToList();
            var line = lines.FirstOrDefault(l => l.MenuItemId == menuItemId);
            if (line == null) return;

            if (quantity <= 0) lines.Remove(line);
            else line.Quantity = quantity;

            cart.Lines = lines;
            Save(cart);
        }

        public void RemoveItem(int menuItemId)
        {
            var cart = GetCart();
            cart.Lines = cart.Lines.Where(l => l.MenuItemId != menuItemId).ToList();
            Save(cart);
        }

        public void Clear() => Session.Remove(CartKey);
    }
}
