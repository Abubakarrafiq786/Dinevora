using Dineovra.DataAccess.Interface;
using Dinevora.Data;
using DInevora.Entities.Entities;
using DInevora.Services.Interface;
using Dinvora.Commons.Enumeration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dinevora.Controllers
{
    public class AccountController : Controller
    {
        //private readonly UserManager<ApplicationUser> _users;
        //private readonly SignInManager<ApplicationUser> _signIn;
        //private readonly IUnitOfWork _uow;
        //private readonly ISubscriptionService _subs;
        //private readonly ILogger<AccountController> _log;

        //public AccountController(
        //    UserManager<ApplicationUser> users,
        //    SignInManager<ApplicationUser> signIn,
        //    IUnitOfWork uow,
        //    ISubscriptionService subs,
        //    ILogger<AccountController> log)
        //{
        //    _users = users;
        //    _signIn = signIn;
        //    _uow = uow;
        //    _subs = subs;
        //    _log = log;
        //}

        //[HttpGet]
        //public IActionResult Login(string? returnUrl = null) =>
        //    View(new LoginViewModel { ReturnUrl = returnUrl });

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Login(LoginViewModel vm)
        //{
        //    if (!ModelState.IsValid) return View(vm);

        //    var user = await _users.FindByEmailAsync(vm.Email);
        //    if (user == null) { ModelState.AddModelError("", "Invalid credentials."); return View(vm); }

        //    var result = await _signIn.PasswordSignInAsync(user, vm.Password, vm.RememberMe, false);
        //    if (!result.Succeeded) { ModelState.AddModelError("", "Invalid credentials."); return View(vm); }

        //    if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
        //        return Redirect(vm.ReturnUrl);

        //    return user.Role == "Owner"
        //        ? RedirectToAction("Dashboard", "Admin")
        //        : RedirectToAction("Board", "Kitchen");
        //}

        //[HttpGet]
        //public IActionResult Register() => View(new RegisterOwnerViewModel());

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Register(RegisterOwnerViewModel vm)
        //{
        //    if (!ModelState.IsValid) return View(vm);

        //    if (await _uow.Restaurants.SlugExistsAsync(vm.Slug))
        //    {
        //        ModelState.AddModelError(nameof(vm.Slug), "Slug already taken.");
        //        return View(vm);
        //    }

        //    var restaurant = new Restaurant
        //    {
        //        Name = vm.RestaurantName,
        //        Slug = vm.Slug,
        //        Currency = "USD",
        //        Latitude = 0,
        //        Longitude = 0,
        //        RadiusMeters = 30,
        //        IsActive = true
        //    };
        //    await _uow.Restaurants.AddAsync(restaurant);
        //    await _uow.SaveChangesAsync();

        //    await _subs.CreateAsync(restaurant.Id, (SubscriptionPlan)vm.Plan, months: 1);

        //    var user = new ApplicationUser
        //    {
        //        UserName = vm.Email,
        //        Email = vm.Email,
        //        RestaurantId = restaurant.Id,
        //        Role = "Owner"
        //    };
        //    var created = await _users.CreateAsync(user, vm.Password);
        //    if (!created.Succeeded)
        //    {
        //        ModelState.AddModelError("", string.Join("; ", created.Errors.Select(e => e.Description)));
        //        return View(vm);
        //    }

        //    await _users.AddToRoleAsync(user, "Owner");
        //    await _signIn.SignInAsync(user, isPersistent: false);
        //    return RedirectToAction("Settings", "Admin");
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Logout()
        //{
        //    await _signIn.SignOutAsync();
        //    return RedirectToAction("Login");
        //}

        //public IActionResult Denied() => View();
    }
}
