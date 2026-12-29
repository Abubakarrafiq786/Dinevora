using Dineovra.DataAccess.Implementation;
using Dineovra.DataAccess.Implementation.Repo;
using Dineovra.DataAccess.Interface;
using Dineovra.DataAccess.Interface.IRepo;
using Dinevora.Background;
using Dinevora.Data;
using DInevora.Services.Implementation;
using DInevora.Services.Interface;
using Dinvora.Commons.Background;
using Dinvora.Commons.Fillitter;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DinevoraContext") ?? throw new InvalidOperationException("Connection string 'DinevoraContext' not found.");

builder.Services.AddDbContext<DinevoraContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<DinevoraContext>();

builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, ApplicationClaimsPrincipalFactory>();

// Add services to the container.
builder.Services.AddControllersWithViews();




builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register specific repositories if you need to inject them directly
// (optional — UnitOfWork already exposes them)
builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IRestaurantTableRepository, RestaurantTableRepository>();
builder.Services.AddScoped<IMenuCategoryRepository, MenuCategoryRepository>();
builder.Services.AddScoped<IMenuItemRepository, MenuItemRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IGuestSessionRepository, GuestSessionRepository>();



builder.Services.AddScoped<RequireQrTokenFilter>();
//builder.Services.AddScoped<RequireActiveSubscriptionFilter>();

builder.Services.AddHostedService<RadiusAutoCancelWorker>();


builder.Services.AddScoped<IGeofenceService, GeofenceService>();
builder.Services.AddScoped<IQrTokenService, QrTokenService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IGuestSessionService, GuestSessionService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IKitchenService, KitchenService>();
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();






var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


await DbSeeder.SeedAsync(app.Services);

app.Run();
