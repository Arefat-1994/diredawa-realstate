using System;
using Microsoft.EntityFrameworkCore;
using DireDawaRealEstate.Models;

namespace DireDawaRealEstate.Data
{
    /// <summary>
    /// EF Core DbContext for the Dire Dawa Real Estate application.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<BrokerDetail> Brokers { get; set; }
        public DbSet<Commission> Commissions { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Leave OnConfiguring empty when options are supplied by DI or the design-time factory.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // intentionally left blank
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasIndex(r => r.Name).IsUnique();
            modelBuilder.Entity<ApplicationUser>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Property>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
                entity.Property(p => p.RentPerMonth).HasColumnType("decimal(18,2)");
                entity.HasOne(p => p.Broker)
                      .WithMany(b => b.Properties)
                      .HasForeignKey(p => p.BrokerId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Amount).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Commission>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Amount).HasColumnType("decimal(18,2)");
                entity.Property(c => c.CommissionRate).HasColumnType("decimal(5,2)");
                entity.HasOne(c => c.Broker)
                      .WithMany(b => b.Commissions)
                      .HasForeignKey(c => c.BrokerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // configure Comment.UserId as optional FK to Users (string PK)
            modelBuilder.Entity<Comment>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}