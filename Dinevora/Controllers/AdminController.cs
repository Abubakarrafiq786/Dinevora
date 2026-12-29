using Dineovra.DataAccess.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dinevora.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUnitOfWork _uow;
        public AdminController(IUnitOfWork uow) => _uow = uow;

        public async Task<IActionResult> Tables()
        {
            var restaurantId = int.Parse(User.FindFirst("RestaurantId")!.Value);
            var tables = await _uow.RestaurantTables
                .FindAsync(t => t.RestaurantId == restaurantId);

            // Or compose with Query() for paging/sorting:
            var paged = await _uow.RestaurantTables
                .Query(t => t.RestaurantId == restaurantId)
                .OrderBy(t => t.TableNumber)
                .Skip(0).Take(20)
                .ToListAsync();

            return View(tables);
        }
    }
}
