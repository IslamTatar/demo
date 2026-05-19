using Microsoft.EntityFrameworkCore;
using demo.Models;

namespace demo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<PickupPoint> PickupPoints { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderProduct> OrderProducts { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Host=localhost;Database=postgres;Username=postgres;Password=123;SearchPath=demo";
            
            optionsBuilder.UseNpgsql(connectionString);
            optionsBuilder.UseLowerCaseNamingConvention();
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Таблицы
            modelBuilder.Entity<Product>().ToTable("products");
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<PickupPoint>().ToTable("pickup_points");
            modelBuilder.Entity<Order>().ToTable("orders");
            modelBuilder.Entity<OrderProduct>().ToTable("order_products");
            
            // Первичные ключи
            modelBuilder.Entity<Product>().HasKey(p => p.Id);
            modelBuilder.Entity<User>().HasKey(u => u.Id);
            modelBuilder.Entity<PickupPoint>().HasKey(pp => pp.Id);
            modelBuilder.Entity<Order>().HasKey(o => o.Id);
            modelBuilder.Entity<OrderProduct>().HasKey(op => op.Id);
            
            // Уникальные индексы
            modelBuilder.Entity<Product>().HasIndex(p => p.Article).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Login).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderNumber).IsUnique();
            
            // Связи
            modelBuilder.Entity<Order>()
                .HasOne(o => o.PickupPoint)
                .WithMany()
                .HasForeignKey(o => o.PickupPointId);
            
            base.OnModelCreating(modelBuilder);
        }
    }
}