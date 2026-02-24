using FastFood.DAL.Data;
using FastFood.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FastFood.DAL.Data
{
    public class SeedData
    {
        public static void SeedingData(DataContext _context)
        {
            _context.Database.Migrate();
            if (!_context.Restaurants.Any())
            {
                var nhaHangA = new RestaurantModel
                {
                    
                    Name = "Nhà hàng A",
                    Address = "123 Đường ABC, TP.HCM",
                    Phone = "0909000001",
                    Email = "a@example.com",
                    CreatedDate = DateTime.Now
                };
                var nhaHangB = new RestaurantModel
                {
                   
                    Name = "Nhà hàng B",
                    Address = "456 Đường XYZ, Hà Nội",
                    Phone = "0909000002",
                    Email = "b@example.com",
                    CreatedDate = DateTime.Now
                };
                var nhaHangC = new RestaurantModel
                {
                   
                    Name = "Nhà hàng C",
                    Address = "789 Đường DEF, Đà Nẵng",
                    Phone = "0909000003",
                    Email = "c@example.com",
                    CreatedDate = DateTime.Now
                };

                _context.Restaurants.AddRange(nhaHangA, nhaHangB, nhaHangC);
                _context.SaveChanges();
            }
            // ✅ Seed Categories + Products
            if (!_context.Products.Any())
            {
                var pho = new CategoryModel { Name = "Phở", Slug = "phở", Description = "Món phở truyền thống Việt Nam", Status = 1 };
                var com = new CategoryModel { Name = "Cơm", Slug = "cơm", Description = "Các món cơm tấm, cơm chiên", Status = 1 };
                var mi = new CategoryModel { Name = "Mì", Slug = "mì", Description = "Mì Quảng, mì xào, mì nước", Status = 1 };
                var drink = new CategoryModel { Name = "Đồ uống", Slug = "nước", Description = "Nước ngọt, trà đá, cà phê", Status = 1 };

                _context.Products.AddRange(
                    // Nhà hàng A
                    new ProductModel { Name = "Phở gà", Slug = "phoga", Description = "Phở gà thanh đạm", Image = "pho-ga.jpg", Category =pho, Price = 40000, RestaurantId = 1 },
                    new ProductModel { Name = "Phở bò", Slug = "phobo", Description = "Phở bò nước dùng đậm đà", Image = "pho-bo.jpg", Category = pho, Price = 45000, RestaurantId = 1 },

                    // Nhà hàng B
                    new ProductModel { Name = "Cơm tấm sườn", Slug = "comtam-suon", Description = "Cơm tấm với sườn nướng", Image = "comtam.jpg", Category = com, Price = 35000, RestaurantId = 2 },
                    new ProductModel { Name = "Cơm chiên hải sản", Slug = "comchien-hs", Description = "Cơm chiên hải sản thơm ngon", Image = "comchien.jpg", Category = com, Price = 50000, RestaurantId = 2 },

                    // Nhà hàng C
                    new ProductModel { Name = "Mì Quảng", Slug = "miquang", Description = "Mì Quảng đặc sản Đà Nẵng", Image = "miquang.jpg", Category = mi, Price = 45000, RestaurantId = 3 },
                    new ProductModel { Name = "Mì xào bò", Slug = "mixao-bo", Description = "Mì xào bò thơm ngon", Image = "mixao.jpg", Category = mi, Price = 55000, RestaurantId = 3 },

                    // Đồ uống chung
                    new ProductModel { Name = "Trà đá", Slug = "trada", Description = "Trà đá mát lạnh", Image = "trada.jpg", Category = drink, Price = 5000, RestaurantId = 1 },
                    new ProductModel { Name = "Cà phê sữa đá", Slug = "caphe-suada", Description = "Cà phê sữa đá truyền thống", Image = "caphe.jpg", Category = drink, Price = 20000, RestaurantId = 2 },
                    new ProductModel { Name = "Nước ngọt", Slug = "nuocngot", Description = "Coca, Pepsi, 7Up", Image = "nuocngot.jpg", Category = drink, Price = 15000, RestaurantId = 3 }
                );

                _context.SaveChanges();
            }
            if (!_context.Drones.Any())
            {
                var drones = new List<DroneModel>
        {
            new DroneModel
            {
                
                DroneCode = "DR001",
                Status = "Available",
                BatteryLevel = 100,
                Latitude = 10.8123,   // Vị trí TP.HCM
                Longitude = 106.7123
            },
            new DroneModel
            {
                
                DroneCode = "DR002",
                Status = "Available",
                BatteryLevel = 95,
                Latitude = 21.0278,   // Vị trí Hà Nội
                Longitude = 105.8342
            },
            new DroneModel
            {
               
                DroneCode = "DR003",
                Status = "Available",
                BatteryLevel = 90,
                Latitude = 16.0678,   // Vị trí Đà Nẵng
                Longitude = 108.2208
            }
        };

                _context.Drones.AddRange(drones);
                _context.SaveChanges();
            }
        }
        //Seed Roles 
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "User","Restaurant" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
        //Gán Role Admin
        public static async Task SeedAdminAsync(UserManager<AppUserModel> userManager)
        {
            string adminEmail = "admin@gmail.com";
            string password = "Admin@123";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new AppUserModel
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true,
                     FullName = "FastFood Admin"
                    ,
                    CreatedDate = DateTime.Now
                };

                var result = await userManager.CreateAsync(adminUser, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
        // Seed Restaurant User
        /*
        public static async Task SeedRestaurantAsync(UserManager<AppUserModel> userManager)
        {
            var restaurants = new[]
             {
                new { Email = "restaurant1@gmail.com", UserName = "restaurant1", FullName = "Nhà hàng A", RestaurantId = 1 },
                new { Email = "restaurant2@gmail.com", UserName = "restaurant2", FullName = "Nhà hàng B", RestaurantId = 4 },
                new { Email = "restaurant3@gmail.com", UserName = "restaurant3", FullName = "Nhà hàng C", RestaurantId = 5 }

            };

            foreach (var r in restaurants)
            {
                if (await userManager.FindByEmailAsync(r.Email) == null)
                {
                    var restaurantUser = new AppUserModel
                    {
                        UserName = r.UserName,
                        Email = r.Email,
                        EmailConfirmed = true,
                        FullName = r.FullName,
                        CreatedDate = DateTime.Now,
                        RestaurantId = r.RestaurantId
                    };

                    var result = await userManager.CreateAsync(restaurantUser, "Test@123");
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(restaurantUser, "Restaurant");
                    }
                }
            }
        }*/
    }
    }

