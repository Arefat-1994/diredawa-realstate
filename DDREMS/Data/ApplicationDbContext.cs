using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DireDawaRealEstate.Models;

namespace DireDawaRealEstate.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Property> Properties { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<BrokerDetail> BrokerDetails { get; set; }
        public DbSet<PaymentSchedule> PaymentSchedules { get; set; }
        public DbSet<Commission> Commissions { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<PropertyImage> PropertyImages { get; set; }
        public DbSet<LegalDocument> LegalDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationships
            builder.Entity<Property>()
                .HasMany(p => p.Rooms)
                .WithOne(r => r.Property)
                .HasForeignKey(r => r.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Property>()
                .HasMany(p => p.Transactions)
                .WithOne(t => t.Property)
                .HasForeignKey(t => t.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Transaction>()
                .HasMany(t => t.PaymentSchedules)
                .WithOne(p => p.Transaction)
                .HasForeignKey(p => p.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<BrokerDetail>()
                .HasMany(b => b.Commissions)
                .WithOne(c => c.Broker)
                .HasForeignKey(c => c.BrokerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.Entity<Property>()
                .HasIndex(p => new { p.Latitude, p.Longitude });

            builder.Entity<Property>()
                .HasIndex(p => p.Status);

            builder.Entity<Transaction>()
                .HasIndex(t => t.TransactionDate);

            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.UserType);
        }
    }
}