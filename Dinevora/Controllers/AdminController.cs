using Dineovra.DataAccess.Interface;
using Dinevora.Controllers.basecontroller;
using DInevora.Entities.Viewmodels;
using DInevora.Services.Implementation;
using DInevora.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dinevora.Controllers
{
    public class AdminController : BaseController
    {
        private readonly IUnitOfWork _uow;
        private readonly IAdminDashboardService _dash;
        private readonly ISubscriptionService _subs;

        public AdminController(IUnitOfWork uow, IAdminDashboardService dash, ISubscriptionService subs)
        {
            _uow = uow;
            _dash = dash;
            _subs = subs;
        }

        //private int RestaurantId => int.Parse(User.FindFirst("RestaurantId")!.Value);
        //private int RestaurantId
        //{
        //    get
        //    {
        //        try
        //        {
        //            var value = RestaurantId;
        //            if (string.IsNullOrWhiteSpace(value))
        //                throw new InvalidOperationException("RestaurantId claim is missing.");

        //            if (!int.TryParse(value, out var id))
        //                throw new InvalidOperationException($"RestaurantId claim '{value}' is not a valid integer.");

        //            return id;
        //        }
        //        catch (Exception ex)
        //        {
        //            // Log if you have a logger; otherwise rethrow a cleaner exception
        //            throw new InvalidOperationException(
        //                "Unable to resolve RestaurantId for the current user.", ex);
        //        }
        //    }
        //}
        // Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var vm = await _dash.GetDashboardAsync(RestaurantId);
            return View(vm);
        }

        // ---------- Categories ----------
        public async Task<IActionResult> Categories()
        {
            var cats = await _uow.MenuCategories.GetActiveByRestaurantAsync(RestaurantId);
            return View(cats);
        }

        public IActionResult CreateCategory() => View(new CategoryFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(CategoryFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            await _uow.MenuCategories.AddAsync(new()
            {
                RestaurantId = RestaurantId,
                Name = vm.Name,
                SortOrder = vm.SortOrder,
                IsActive = vm.IsActive
            });
            await _uow.SaveChangesAsync();
            return RedirectToAction(nameof(Categories));
        }

        public async Task<IActionResult> EditCategory(int id)
        {
            var c = await _uow.MenuCategories.GetByIdAsync(id);
            if (c == null) return NotFound();
            return View(new CategoryFormViewModel
            {
                Id = c.Id,
                Name = c.Name,
                SortOrder = c.SortOrder,
                IsActive = c.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, CategoryFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var c = await _uow.MenuCategories.GetByIdAsync(id);
            if (c == null) return NotFound();

            c.Name = vm.Name;
            c.SortOrder = vm.SortOrder;
            c.IsActive = vm.IsActive;
            _uow.MenuCategories.Update(c);
            await _uow.SaveChangesAsync();
            return RedirectToAction(nameof(Categories));
        }

        // ---------- Menu items ----------
        public async Task<IActionResult> MenuItems()
        {
            var cats = await _uow.MenuCategories.GetActiveByRestaurantAsync(RestaurantId);
            var all = await _uow.MenuItems.FindAsync(m => m.RestaurantId == RestaurantId);
            ViewBag.Categories = cats;
            return View(all);
        }

        public async Task<IActionResult> CreateMenuItem()
        {
            var vm = new MenuItemFormViewModel
            {
                Categories = (await _uow.MenuCategories.GetActiveByRestaurantAsync(RestaurantId))
                    .Select(c => new CategoryOptionViewModel { Id = c.Id, Name = c.Name }).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMenuItem(MenuItemFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = (await _uow.MenuCategories.GetActiveByRestaurantAsync(RestaurantId))
                    .Select(c => new CategoryOptionViewModel { Id = c.Id, Name = c.Name }).ToList();
                return View(vm);
            }
            await _uow.MenuItems.AddAsync(new()
            {
                RestaurantId = RestaurantId,
                CategoryId = vm.CategoryId,
                Name = vm.Name,
                Description = vm.Description,
                Price = vm.Price,
                ImageUrl = vm.ImageUrl,
                IsAvailable = vm.IsAvailable
            });
            await _uow.SaveChangesAsync();
            return RedirectToAction(nameof(MenuItems));
        }

        public async Task<IActionResult> EditMenuItem(int id)
        {
            var m = await _uow.MenuItems.GetByIdAsync(id);
            if (m == null) return NotFound();
            var vm = new MenuItemFormViewModel
            {
                Id = m.Id,
                CategoryId = m.CategoryId,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                ImageUrl = m.ImageUrl,
                IsAvailable = m.IsAvailable,
                Categories = (await _uow.MenuCategories.GetActiveByRestaurantAsync(RestaurantId))
                    .Select(c => new CategoryOptionViewModel { Id = c.Id, Name = c.Name }).ToList()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMenuItem(int id, MenuItemFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Categories = (await _uow.MenuCategories.GetActiveByRestaurantAsync(RestaurantId))
                    .Select(c => new CategoryOptionViewModel { Id = c.Id, Name = c.Name }).ToList();
                return View(vm);
            }
            var m = await _uow.MenuItems.GetByIdAsync(id);
            if (m == null) return NotFound();
            m.CategoryId = vm.CategoryId;
            m.Name = vm.Name;
            m.Description = vm.Description;
            m.Price = vm.Price;
            m.ImageUrl = vm.ImageUrl;
            m.IsAvailable = vm.IsAvailable;
            _uow.MenuItems.Update(m);
            await _uow.SaveChangesAsync();
            return RedirectToAction(nameof(MenuItems));
        }

        // ---------- Tables ----------
        public async Task<IActionResult> Tables()
        {
            var tables = await _uow.RestaurantTables.GetByRestaurantAsync(RestaurantId);
            var sub = await _subs.GetActiveAsync(RestaurantId);
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            return View(new TableListViewModel
            {
                RestaurantId = RestaurantId,
                MaxTables = sub?.MaxTables ?? 0,
                ActiveTableCount = tables.Count(t => t.IsActive),
                Tables = tables.Select(t => new TableRowViewModel
                {
                    Id = t.Id,
                    TableNumber = t.TableNumber,
                    QrToken = t.QrToken,
                    IsActive = t.IsActive,
                    MenuUrl = $"{baseUrl}/menu/{t.QrToken}",
                    QrImageUrl = Url.Action("QrImage", "Admin", new { id = t.Id })!
                }).ToList()
            });
        }

        public IActionResult CreateTable() => View(new TableFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTable(TableFormViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            if (await _uow.RestaurantTables.TableNumberExistsAsync(RestaurantId, vm.TableNumber))
            {
                ModelState.AddModelError(nameof(vm.TableNumber), "Table number already exists.");
                return View(vm);
            }
            var sub = await _subs.GetActiveAsync(RestaurantId);
            var count = await _uow.RestaurantTables.CountActiveByRestaurantAsync(RestaurantId);
            if (sub != null && count >= sub.MaxTables)
            {
                ModelState.AddModelError("", $"Plan limit reached ({sub.MaxTables} tables).");
                return View(vm);
            }

            await _uow.RestaurantTables.AddAsync(new()
            {
                RestaurantId = RestaurantId,
                TableNumber = vm.TableNumber,
                IsActive = vm.IsActive,
                QrToken = Guid.NewGuid()
            });
            await _uow.SaveChangesAsync();
            return RedirectToAction(nameof(Tables));
        }

        public async Task<IActionResult> QrImage(int id)
        {
            var table = await _uow.RestaurantTables.GetByIdAsync(id);
            if (table == null) return NotFound();

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var url = $"{baseUrl}/menu/{table.QrToken}";
            var png = new QrTokenService().GenerateQrPng(url);
            return File(png, "image/png");
        }

        // ---------- Orders ----------
        public async Task<IActionResult> Orders(DateTime? from, DateTime? to, string? status, int page = 1)
        {
            var list = await _uow.Orders.GetByRestaurantAsync(RestaurantId, from, to);
            if (!string.IsNullOrWhiteSpace(status))
                list = list.Where(o => o.Status.ToString()
                    .Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();

            var pageSize = 20;
            var total = list.Count;
            var items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return View(new OrderListViewModel
            {
                From = from,
                To = to,
                StatusFilter = status,
                Paged = new PagedResultViewModel<OrderRowViewModel>
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = total,
                    Items = items.Select(o => new OrderRowViewModel
                    {
                        Id = o.Id,
                        OrderNumber = o.OrderNumber,
                        TableNumber = o.Table?.TableNumber ?? "—",
                        Status = o.Status.ToString(),
                        PaymentMethod = o.PaymentMethod.ToString(),
                        PaymentStatus = o.PaymentStatus.ToString(),
                        Subtotal = o.Subtotal,
                        CreatedAt = o.CreatedAt
                    }).ToList()
                }
            });
        }

        public async Task<IActionResult> OrderDetail(int id)
        {
            var o = await _uow.Orders.GetWithItemsAndTableAsync(id);
            if (o == null || o.RestaurantId != RestaurantId) return NotFound();

            return View(new OrderDetailViewModel
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                TableNumber = o.Table?.TableNumber ?? "—",
                Status = o.Status.ToString(),
                PaymentMethod = o.PaymentMethod.ToString(),
                PaymentStatus = o.PaymentStatus.ToString(),
                Subtotal = o.Subtotal,
                Notes = o.Notes,
                CancellationReason = o.CancellationReason?.ToString(),
                CreatedAt = o.CreatedAt,
                UpdatedAt = o.UpdatedAt,
                Items = o.Items.Select(i => new OrderLineViewModel
                {
                    Name = i.ItemNameSnapshot,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPriceSnapshot,
                    Notes = i.Notes
                }).ToList()
            });
        }

        // ---------- Settings ----------
        public async Task<IActionResult> Settings()
        {
            var r = await _uow.Restaurants.GetWithSubscriptionAsync(RestaurantId);
            if (r == null) return NotFound();
            return View(new RestaurantSettingsViewModel
            {
                Name = r.Name,
                Slug = r.Slug,
                Address = r.Address,
                Currency = r.Currency,
                Latitude = r.Latitude,
                Longitude = r.Longitude,
                RadiusMeters = r.RadiusMeters,
                AllowedRadiusMeters = r.Subscription?.AllowedRadiusMeters ?? r.RadiusMeters
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(RestaurantSettingsViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var r = await _uow.Restaurants.GetWithSubscriptionAsync(RestaurantId);
            if (r == null) return NotFound();

            r.Name = vm.Name;
            r.Slug = vm.Slug;
            r.Address = vm.Address;
            r.Currency = vm.Currency;
            r.Latitude = vm.Latitude;
            r.Longitude = vm.Longitude;
            r.UpdatedAt = DateTime.UtcNow;

            _uow.Restaurants.Update(r);
            await _uow.SaveChangesAsync();

            if (vm.RadiusMeters > 0)
                await _subs.UpdateRadiusAsync(RestaurantId, vm.RadiusMeters);

            TempData["Success"] = "Settings saved.";
            return RedirectToAction(nameof(Settings));
        }
    }
}
