using FastFood.BLL.Account;
using FastFood.BLL.Address;
using FastFood.BLL.Admin;
using FastFood.BLL.Cart;
using FastFood.BLL.Category;
using FastFood.BLL.Customer;
using FastFood.BLL.Dashboard;
using FastFood.BLL.Drone;
using FastFood.BLL.Order;
using FastFood.BLL.Product;
using FastFood.BLL.VNPAY;
using FastFood.DAL.Data;
using FastFood.DAL.Models;
using FastFood.DAL.Repository.Address;
using FastFood.DAL.Repository.Cart;
using FastFood.DAL.Repository.Category;
using FastFood.DAL.Repository.Customer;
using FastFood.DAL.Repository.Drone;
using FastFood.DAL.Repository.Order;
using FastFood.DAL.Repository.Product;
using FastFood.DAL.Repository.Restaurant;
using FastFood.UI.Hubs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

//Connect Db
builder.Services.AddDbContext<DataContext>(options =>
{
    options.UseSqlServer(builder.Configuration["ConnectionStrings:ConnectedDb"]);
});
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(_ => true); // cho phép tất cả origin
    });
});
//Add service
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.IsEssential = true;
});
builder.Services.AddIdentity<AppUserModel, IdentityRole>()
    .AddEntityFrameworkStores<DataContext>().AddDefaultTokenProviders();
builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings.
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    // User settings.

    options.User.RequireUniqueEmail = true;
});
// Add Service Product
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
// Add Service Category
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
// Add Service Cart
builder.Services.AddScoped<ICartService,SessionCartService>();
//
builder.Services.AddScoped<IAccountService, AccountService>();
// Add Service Order
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IVnPayService, VnPayService>();
// Add Service Address
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IAddressService, AddressService>();
// Add Service Drone
builder.Services.AddScoped<IDroneRepository, DroneRepository>();
builder.Services.AddScoped<IDroneService, DroneService>();
//Add Service Dashboard Restaurant
builder.Services.AddScoped<IDashboardService, DashboardService>();
//Add Service Admin Service
builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
builder.Services.AddScoped<IAdminService, AdminService>();
//Add Service Customer
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
//Add SignHub
builder.Services.AddScoped<IOrderNotifier, OrderNotifier>();
builder.Services.AddScoped<IDroneNotifier, DroneNotifier>();
builder.Services.AddSignalR();

var app = builder.Build();
app.UseStatusCodePagesWithRedirects("/Home/Error?statuscode={0}");
app.UseSession();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
//Area Route
app.MapControllerRoute(
    name: "Areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "category",
    pattern: "/category/{Slug?}",
    defaults: new { controller = "Category", action = "Index" });

//Custom Route lưu ý phải đặt trên default
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHub<OrderHub>("/orderHub");
app.MapHub<DroneHub>("/droneHub");

//SeedingData
var context = app.Services.CreateScope().ServiceProvider.GetRequiredService<DataContext>();
SeedData.SeedingData(context);
//SeedRole
var roleManager = app.Services.CreateScope().ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
var userManager = app.Services.CreateScope().ServiceProvider.GetRequiredService<UserManager<AppUserModel>>();
await SeedData.SeedRolesAsync(roleManager);
await SeedData.SeedAdminAsync(userManager);
//await SeedData.SeedRestaurantAsync(userManager);


app.Run();
