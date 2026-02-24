using Microsoft.EntityFrameworkCore;
using FastFood.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace FastFood.DAL.Data
{
    public class DataContext : IdentityDbContext<AppUserModel>
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }
        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<OrderModel> Orders { get; set; }
        public DbSet<OrderDetailModel> OrderDetails { get; set; }
        public DbSet<AddressModel> Addresses { get; set; }
        public DbSet<RestaurantModel> Restaurants { get; set; }
        public DbSet<DroneModel> Drones { get; set; }
        public DbSet<CustomerModel> Customers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OrderModel>()
                .HasOne(o => o.ShippingAddress)
                .WithMany()
                .HasForeignKey(o => o.ShippingAddressId)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
