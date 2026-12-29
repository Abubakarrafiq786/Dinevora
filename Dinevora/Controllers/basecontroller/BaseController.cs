using Microsoft.AspNetCore.Mvc;

namespace Dinevora.Controllers.basecontroller
{
    public class BaseController : Controller
    {
        protected string? UserId => User.FindFirst("UserId")?.Value;

        protected string? UserEmail => User.FindFirst("Email")?.Value
                                       ?? User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

        protected string? RestaurantName => User.FindFirst("RestaurantName")?.Value;

        protected string? RoleName => User.FindFirst("Role")?.Value;

        protected bool TryGetRestaurantId(out int restaurantId)
        {
            restaurantId = 0;
            var value = User.FindFirst("RestaurantId")?.Value;
            return !string.IsNullOrWhiteSpace(value) && int.TryParse(value, out restaurantId);
        }

        protected int RestaurantId
        {
            get
            {
                if (!TryGetRestaurantId(out var id))
                    throw new InvalidOperationException(
                        "RestaurantId claim is missing or invalid for the current user.");
                return id;
            }
        }

        protected IActionResult? GuardRestaurantId(out int restaurantId)
        {
            if (TryGetRestaurantId(out restaurantId)) return null;
            return RedirectToAction("Login", "Account",
                new { returnUrl = Request.Path });
        }
    }
}
