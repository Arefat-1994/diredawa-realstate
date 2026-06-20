using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using DireDawaRealEstate.Web.Models;

namespace DireDawaRealEstate.Web.Data
{
    public static class SeedData
    {
        public static async Task EnsureSeedDataAsync(IServiceProvider services)
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var db = services.GetRequiredService<ApplicationDbContext>();

            string[] roles = new[] { "SystemAdmin", "PropertyAdmin", "HouseAdmin", "Broker", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var adminEmail = "admin@local";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "SystemAdmin");
            }

            // Add sample broker + properties if none
            if (await db.Brokers.CountAsync() == 0)
            {
                var broker = new BrokerDetail
                {
                    FullName = "Sample Broker",
                    Email = "broker@local",
                    PhoneNumber = "0911000000",
                    LicenseNumber = "BRK-001"
                };
                db.Brokers.Add(broker);
                await db.SaveChangesAsync();

                db.Properties.Add(new Property
                {
                    Title = "Sample House A",
                    Description = "Sample description A",
                    PropertyType = "House",
                    Price = 120000m,
                    Latitude = 9.593,
                    Longitude = 41.866,
                    Address = "Sample Address A",
                    BrokerId = broker.Id
                });

                db.Properties.Add(new Property
                {
                    Title = "Sample House B",
                    Description = "Sample description B",
                    PropertyType = "House",
                    Price = 85000m,
                    Latitude = 9.598,
                    Longitude = 41.872,
                    Address = "Sample Address B",
                    BrokerId = broker.Id
                });

                await db.SaveChangesAsync();
            }
        }
    }
}