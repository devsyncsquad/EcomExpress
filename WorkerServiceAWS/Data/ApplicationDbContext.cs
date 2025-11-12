using Microsoft.EntityFrameworkCore;
using WorkerServiceAWS.Model;

namespace WorkerServiceAWS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // Orders & Order Items
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        public DbSet<CatalogItem> CatalogItems { get; set; }
        //Stores & Managment 
        public DbSet<Store> Stores { get; set; }
        public DbSet<Api> Apis { get; set; }
        public DbSet<Schedule> ApiSchedules { get; set; }
        public DbSet<Channel> Channels { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<ClientChannel> ClientChannels { get; set; }
        public DbSet<VStore> VStores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<VStore>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("VStores"); // Optional, for clarity
            });

            modelBuilder.Entity<CatalogItem>(entity =>
            {
                entity.Property(c => c.catalogAsin).HasMaxLength(50) .IsRequired(false);
            });

        }
    }
}
