using DInevora.Entities.Viewmodels;
using DInevora.Services.Interface;
using Dinvora.Commons.Enumeration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dinevora.Controllers
{
    [Authorize(Roles = "Kitchen,Owner")]
    //[RequireActiveSubscription]
    public class KitchenController : Controller
    {
        private readonly IKitchenService _kitchen;
        public KitchenController(IKitchenService kitchen) => _kitchen = kitchen;

        private int RestaurantId => int.Parse(User.FindFirst("RestaurantId")!.Value);

        public async Task<IActionResult> Board()
        {
            var vm = await _kitchen.GetBoardAsync(RestaurantId);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(UpdateOrderStatusViewModel model)
        {
            var ok = await _kitchen.UpdateStatusAsync(
                model.OrderId, (OrderStatus)model.NewStatus, RestaurantId);
            if (!ok) return BadRequest("Invalid status transition.");

            return Json(new { ok = true });
        }
    }
}
