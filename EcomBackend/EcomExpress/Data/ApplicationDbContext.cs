using EcomExpress.Model;
using EcomExpress.Model.APISchidules;
using EcomExpress.Model.Order;
using EcomExpress.Model.Products;
using EcomExpress.Model.Stores;
using EcomExpress.Model.UserManagement;
using Microsoft.EntityFrameworkCore;

namespace EcomExpress.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        public DbSet<ProductCatalogItems> CatalogItems { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<APIs> APIs { get; set; }
        public DbSet<ApiSchedule> ApiSchedules { get; set; }
        public DbSet<APILog> APILog { get; set; }
        
        // Views 
        public DbSet<OrdersSummary> OrderSummary { get; set; }
        public DbSet<V_ProductOrderDetails> V_Product_Orders_Details { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<MainMenus> MainMenus { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<SubMenus> SubMenus { get; set; }
        public DbSet<SubMenuRoles> SubMenuRoles { get; set; }
        public DbSet<UserRole> UserRole { get; set; }
        public DbSet<VUserMenu> VUserMenu { get; set; }
        public DbSet<VUserSubMenu> VUserSubMenu { get; set; }
        public DbSet<VUserMainMenu> VUserMainMenu { get; set; }
        public DbSet<VUserRole> VUserRole { get; set; }
        public DbSet<VOrders> VOrders { get; set; }
        public DbSet<UserStores> UserStores { get; set; }
        public DbSet<VUserStore> VUserStore { get; set; }
        public DbSet<VOrderItem> VOrderItems { get; set; }
        public DbSet<AssignOrder> AssignOrder { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>().HasKey(a => a.OrderId);
            modelBuilder.Entity<OrderItems>().HasKey(a => a.ItemId);
            modelBuilder.Entity<ProductCatalogItems>().HasKey(a => a.CatalogItemId);
            modelBuilder.Entity<ProductCatalogItems>().Ignore(p => p.Images);
            modelBuilder.Entity<Store>().HasKey(a => a.StoreId);
            // api schedule
            modelBuilder.Entity<APIs>().HasKey(a => a.ApiId);
            modelBuilder.Entity<ApiSchedule>().HasKey(a => a.ScheduleId);
            modelBuilder.Entity<APILog>().HasKey(a => a.APILogID);

            modelBuilder.Entity<VOrderItem>().HasNoKey();
            modelBuilder.Entity<V_ProductOrderDetails>().HasNoKey();
            modelBuilder.Entity<OrdersSummary>().HasNoKey();
            modelBuilder.Entity<VOrders>().HasNoKey();
            modelBuilder.Entity<VOrderItem>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("VOrderItems");
            });
        }
    }
}
