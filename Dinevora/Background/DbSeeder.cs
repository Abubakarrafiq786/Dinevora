using Dinevora.Data;
using DInevora.Entities.Entities;
using Dinvora.Commons.Enumeration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Dinevora.Background
{
    public class DbSeeder
    {
        private const string AdminEmail = "admin@gmail.com";
        private const string AdminPassword = "Admin@1122";

        private const string RestaurantName = "AK Group of Resturant";
        private const string RestaurantSlug = "ak-group-of-resturant";

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var sp = scope.ServiceProvider;

            var db = sp.GetRequiredService<DinevoraContext>();
            var users = sp.GetRequiredService<UserManager<ApplicationUser>>();
            var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
            var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

            try
            {
                await db.Database.MigrateAsync();

                // ---------- 1. Roles ----------
                foreach (var roleName in new[] { "SuperAdmin", "Owner", "Kitchen" })
                {
                    if (!await roles.RoleExistsAsync(roleName))
                        await roles.CreateAsync(new IdentityRole(roleName));
                }

                // ---------- 2. Restaurant ----------
                var restaurant = await db.Restaurants
                    .Include(r => r.Subscription)
                    .FirstOrDefaultAsync(r => r.Slug == RestaurantSlug);

                if (restaurant == null)
                {
                    restaurant = new Restaurant
                    {
                        Name = RestaurantName,
                        Slug = RestaurantSlug,
                        Address = "123 Main Street",
                        Currency = "PKR",
                        Latitude = 31.5204,
                        Longitude = 74.3587,
                        RadiusMeters = 50,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    db.Restaurants.Add(restaurant);
                    await db.SaveChangesAsync();
                    logger.LogInformation("Seeded restaurant: {Name}", restaurant.Name);
                }

                // ---------- 3. Subscription ----------
                if (restaurant.Subscription == null)
                {
                    restaurant.Subscription = new Subscription
                    {
                        RestaurantId = restaurant.Id,
                        Plan = SubscriptionPlan.Growth,
                        StartDate = DateTime.UtcNow,
                        EndDate = DateTime.UtcNow.AddMonths(12),
                        IsActive = true,
                        MaxTables = 30,
                        AllowedRadiusMeters = 50,
                        PaymentReference = "SEED-001"
                    };
                    db.Subscriptions.Add(restaurant.Subscription);
                    await db.SaveChangesAsync();
                    logger.LogInformation("Seeded Growth subscription.");
                }

                // ---------- 4. Tables ----------
                if (!await db.RestaurantTables.AnyAsync(t => t.RestaurantId == restaurant.Id))
                {
                    for (int i = 1; i <= 10; i++)
                    {
                        db.RestaurantTables.Add(new RestaurantTable
                        {
                            RestaurantId = restaurant.Id,
                            TableNumber = $"T-{i:00}",
                            QrToken = Guid.NewGuid(),
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                    await db.SaveChangesAsync();
                    logger.LogInformation("Seeded 10 tables with QR tokens.");
                }

                // ---------- 5. Categories + Menu ----------
                if (!await db.MenuCategories.AnyAsync(c => c.RestaurantId == restaurant.Id))
                {
                    var starters = new MenuCategory { RestaurantId = restaurant.Id, Name = "Starters", SortOrder = 1, IsActive = true };
                    var mains = new MenuCategory { RestaurantId = restaurant.Id, Name = "Main Course", SortOrder = 2, IsActive = true };
                    var drinks = new MenuCategory { RestaurantId = restaurant.Id, Name = "Drinks", SortOrder = 3, IsActive = true };

                    db.MenuCategories.AddRange(starters, mains, drinks);
                    await db.SaveChangesAsync();

                    db.MenuItems.AddRange(
                        new MenuItem { RestaurantId = restaurant.Id, CategoryId = starters.Id, Name = "Chicken Tikka", Description = "Grilled chicken skewers", Price = 550m, IsAvailable = true, CreatedAt = DateTime.UtcNow },
                        new MenuItem { RestaurantId = restaurant.Id, CategoryId = starters.Id, Name = "Samosa", Description = "Crispy potato samosa", Price = 120m, IsAvailable = true, CreatedAt = DateTime.UtcNow },
                        new MenuItem { RestaurantId = restaurant.Id, CategoryId = mains.Id, Name = "Beef Karahi", Description = "Spicy beef karahi", Price = 1850m, IsAvailable = true, CreatedAt = DateTime.UtcNow },
                        new MenuItem { RestaurantId = restaurant.Id, CategoryId = mains.Id, Name = "Chicken Biryani", Description = "Fragrant basmati rice", Price = 650m, IsAvailable = true, CreatedAt = DateTime.UtcNow },
                        new MenuItem { RestaurantId = restaurant.Id, CategoryId = drinks.Id, Name = "Fresh Lime", Description = "Chilled lime soda", Price = 180m, IsAvailable = true, CreatedAt = DateTime.UtcNow },
                        new MenuItem { RestaurantId = restaurant.Id, CategoryId = drinks.Id, Name = "Mineral Water", Description = "500ml bottled water", Price = 100m, IsAvailable = true, CreatedAt = DateTime.UtcNow }
                    );
                    await db.SaveChangesAsync();
                    logger.LogInformation("Seeded categories and menu items.");
                }

                // ---------- 6. Owner user ----------
                var owner = await users.FindByEmailAsync(AdminEmail);
                if (owner == null)
                {
                    owner = new ApplicationUser
                    {
                        UserName = AdminEmail,
                        Email = AdminEmail,
                        EmailConfirmed = true,
                        RestaurantId = restaurant.Id,
                        Role = "Owner"
                    };

                    var result = await users.CreateAsync(owner, AdminPassword);
                    if (!result.Succeeded)
                    {
                        logger.LogError("Failed to create admin user: {Errors}",
                            string.Join("; ", result.Errors.Select(e => e.Description)));
                    }
                    else
                    {
                        await users.AddToRoleAsync(owner, "Owner");
                        logger.LogInformation("Seeded owner user {Email}", AdminEmail);
                    }
                }
                else
                {
                    if (owner.RestaurantId != restaurant.Id)
                    {
                        owner.RestaurantId = restaurant.Id;
                        owner.Role = "Owner";
                        await users.UpdateAsync(owner);
                    }
                    if (!await users.IsInRoleAsync(owner, "Owner"))
                        await users.AddToRoleAsync(owner, "Owner");
                }

                // ---------- 7. Kitchen user ----------
                const string kitchenEmail = "kitchen@gmail.com";
                const string kitchenPassword = "Kitchen@1122";
                var kitchen = await users.FindByEmailAsync(kitchenEmail);
                if (kitchen == null)
                {
                    kitchen = new ApplicationUser
                    {
                        UserName = kitchenEmail,
                        Email = kitchenEmail,
                        EmailConfirmed = true,
                        RestaurantId = restaurant.Id,
                        Role = "Kitchen"
                    };
                    var r = await users.CreateAsync(kitchen, kitchenPassword);
                    if (r.Succeeded)
                        await users.AddToRoleAsync(kitchen, "Kitchen");
                }

                // ---------- 8. Seed claims for both users ----------
                if (owner != null)
                    await SeedUserClaimsAsync(users, owner, restaurant);
                if (kitchen != null)
                    await SeedUserClaimsAsync(users, kitchen, restaurant);

                logger.LogInformation("Database seeding completed successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");
                throw;
            }
        }

        // -----------------------------------------------------------------
        // Idempotent: replaces any existing claim of the same type
        // -----------------------------------------------------------------
        private static async Task SeedUserClaimsAsync(
            UserManager<ApplicationUser> users,
            ApplicationUser user,
            Restaurant restaurant)
        {
            var desired = new Dictionary<string, string>
            {
                ["UserId"] = user.Id,
                ["Email"] = user.Email ?? string.Empty,
                ["RestaurantId"] = (user.RestaurantId ?? restaurant.Id).ToString(),
                ["RestaurantName"] = restaurant.Name,
                ["Role"] = user.Role ?? string.Empty
            };

            var existing = (await users.GetClaimsAsync(user))
                .GroupBy(c => c.Type)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var (type, value) in desired)
            {
                // Remove any old claim of this type (could be multiple)
                if (existing.TryGetValue(type, out var olds))
                {
                    foreach (var old in olds)
                        await users.RemoveClaimAsync(user, old);
                }

                if (!string.IsNullOrWhiteSpace(value))
                    await users.AddClaimAsync(user, new Claim(type, value));
            }
        }
    }
}
