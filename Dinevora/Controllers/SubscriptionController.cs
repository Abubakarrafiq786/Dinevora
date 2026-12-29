using DInevora.Entities.Viewmodels;
using DInevora.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dinevora.Controllers
{
    [Authorize(Roles = "Owner")]
    public class SubscriptionController : Controller
    {
        private readonly ISubscriptionService _subs;
        public SubscriptionController(ISubscriptionService subs) => _subs = subs;

        private int RestaurantId => int.Parse(User.FindFirst("RestaurantId")!.Value);

        public async Task<IActionResult> Index()
        {
            var vm = await _subs.GetViewModelAsync(RestaurantId);
            return View(vm);
        }

        [AllowAnonymous]
        public IActionResult Expired() => View(new ExpiredViewModel());
    }
}
