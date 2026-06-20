using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DireDawaRealEstate.Data;
using DireDawaRealEstate.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DireDawaRealEstate
{
    public static class SeedData
    {
        public static async Task Initialize(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Create roles if they don't exist
            string[] roleNames = { "SystemAdmin", "PropertyAdmin", "HouseAdmin", "Broker", "Customer" };
            
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create System Admin if not exists
            var adminEmail = "admin@ddre.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    PhoneNumber = "+251911223344",
                    UserType = "SystemAdmin",
                    Address = "Dire Dawa, Ethiopia",
                    IsActive = true,
                    IsVerified = true,
                    RegistrationDate = DateTime.Now
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "SystemAdmin");
                }
            }

            // Create sample properties
            if (!context.Properties.Any())
            {
                var properties = new[]
                {
                    new Property
                    {
                        Title = "Modern Villa in Goro",
                        Description = "Beautiful modern villa with 4 bedrooms, 3 bathrooms, and spacious garden.",
                        PropertyType = "House",
                        Status = "Available",
                        Price = 3500000,
                        Latitude = 9.5941,
                        Longitude = 41.8663,
                        Address = "Goro, Dire Dawa",
                        City = "Dire Dawa",
                        Subcity = "Goro",
                        Bedrooms = 4,
                        Bathrooms = 3,
                        SquareMeters = 250,
                        HasGarage = true,
                        HasGarden = true,
                        HasParking = true,
                        DistanceToSchool = 500,
                        DistanceToHospital = 1500,
                        DistanceToMarket = 300,
                        IsVerified = true,
                        VerificationDate = DateTime.Now,
                        VerifiedBy = "System",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Property
                    {
                        Title = "Apartment for Rent in Kezira",
                        Description = "Fully furnished 2 bedroom apartment in prime location.",
                        PropertyType = "Apartment",
                        Status = "Available",
                        RentPerMonth = 8000,
                        Latitude = 9.5987,
                        Longitude = 41.8621,
                        Address = "Kezira, Dire Dawa",
                        City = "Dire Dawa",
                        Subcity = "Kezira",
                        Bedrooms = 2,
                        Bathrooms = 1,
                        SquareMeters = 90,
                        HasGarage = false,
                        HasGarden = false,
                        HasParking = true,
                        DistanceToSchool = 200,
                        DistanceToHospital = 800,
                        DistanceToMarket = 100,
                        IsVerified = true,
                        VerificationDate = DateTime.Now,
                        VerifiedBy = "System",
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    }
                };

                context.Properties.AddRange(properties);
                await context.SaveChangesAsync();
            }
        }
    }
}