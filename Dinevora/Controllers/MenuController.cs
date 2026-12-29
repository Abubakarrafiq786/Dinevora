using DInevora.Entities.Entities;
using DInevora.Entities.Viewmodels;
using DInevora.Services.Interface;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Dinevora.Controllers
{
    [Route("menu/{token:guid}")]
    //[RequireQrToken]
    public class MenuController : Controller
    {
        private readonly IMenuService _menu;
        private readonly ICartService _cart;
        private readonly IGuestSessionService _sessions;
        private readonly IOrderService _orders;

        public MenuController(IMenuService menu, ICartService cart,
            IGuestSessionService sessions, IOrderService orders)
        {
            _menu = menu;
            _cart = cart;
            _sessions = sessions;
            _orders = orders;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(Guid token)
        {
            var vm = await _menu.BuildMenuAsync(token);
            if (vm == null) return NotFound();

            _cart.SetContext(vm.RestaurantId, vm.TableId, vm.QrToken,
                vm.GuestSessionId, vm.Currency, vm.RadiusMeters);

            return View(vm);
        }

        [HttpPost("ping")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ping([FromForm] LocationPingViewModel model)
        {
            var session = await _sessions.PingAsync(model);
            if (session == null) return NotFound();

            var restaurant = await _sessions.GetAsync(model.GuestSessionId);
            // We need the restaurant radius; load it via the service:
            // (Add a small method to IGuestSessionService or use IUnitOfWork.)
            // For brevity:
            var result = new LocationPingResultViewModel
            {
                InsideRadius = session.IsInsideRadius,
                RadiusMeters = 0,
                DistanceMeters = 0
            };
            return Json(result);
        }

        private int vm_radius(LocationPingViewModel model, GuestSession session)
            => 0; // simplified; see note below

        [HttpPost("cart/add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(Guid token, int itemId, int quantity = 1, string? notes = null)
        {
            var item = await _menu.GetItemAsync(token, itemId);
            if (item == null || !item.IsAvailable)
                return BadRequest("Item unavailable.");

            _cart.AddItem(new MenuItemViewModel
            {
                Id = item.Id,
                Name = item.Name,
                Price = item.Price,
                IsAvailable = item.IsAvailable
            }, quantity, notes);

            return RedirectToAction(nameof(Cart), new { token });
        }

        [HttpGet("cart")]
        public IActionResult Cart(Guid token)
        {
            var cart = _cart.GetCart();
            return View(cart);
        }

        [HttpPost("cart/update")]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateCart(Guid token, int menuItemId, int quantity)
        {
            _cart.UpdateQuantity(menuItemId, quantity);
            return RedirectToAction(nameof(Cart), new { token });
        }

        [HttpPost("cart/remove")]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveFromCart(Guid token, int menuItemId)
        {
            _cart.RemoveItem(menuItemId);
            return RedirectToAction(nameof(Cart), new { token });
        }

        [HttpGet("checkout")]
        public IActionResult Checkout(Guid token)
        {
            var cart = _cart.GetCart();
            return View(cart);
        }

        [HttpPost("place-order")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(Guid token, PlaceOrderViewModel model)
        {
            var cart = _cart.GetCart();
            model.Items = cart.Lines
                .Select(l => new OrderItemInputViewModel
                {
                    MenuItemId = l.MenuItemId,
                    Quantity = l.Quantity,
                    Notes = l.Notes
                }).ToList();

            try
            {
                var order = await _orders.CreateOrderAsync(model);
                _cart.Clear();
                return RedirectToAction(nameof(Confirmation),
                    new { token, orderId = order.Id, gs = model.GuestSessionId });
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Checkout), new { token });
            }
        }

        [HttpGet("confirmation")]
        public async Task<IActionResult> Confirmation(Guid token, int orderId, Guid gs)
        {
            var vm = await _orders.GetConfirmationAsync(orderId, gs);
            if (vm == null) return NotFound();
            return View(vm);
        }

        [HttpGet("tracking")]
        public async Task<IActionResult> Tracking(Guid token, int orderId, Guid gs)
        {
            var vm = await _orders.GetTrackingAsync(orderId, gs);
            if (vm == null) return NotFound();
            return View(vm);
        }
    }
}
