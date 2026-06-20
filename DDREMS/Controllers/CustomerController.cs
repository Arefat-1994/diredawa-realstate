using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using DireDawaRealEstate.Models;
using DireDawaRealEstate.ViewModels;
using DireDawaRealEstate.Data;
using Microsoft.AspNetCore.Identity;
using System;

namespace DireDawaRealEstate.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Customer/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            
            var model = new CustomerDashboardViewModel
            {
                RentedProperties = await _context.Properties
                    .Where(p => p.Status == "Rented" && p.Transactions.Any(t => t.BuyerId == user.Id))
                    .CountAsync(),
                PurchasedProperties = await _context.Properties
                    .Where(p => p.Status == "Sold" && p.Transactions.Any(t => t.BuyerId == user.Id))
                    .CountAsync(),
                ActivePayments = await _context.PaymentSchedules
                    .Where(p => p.Transaction.BuyerId == user.Id && p.Status == "Pending")
                    .CountAsync(),
                RecentTransactions = await _context.Transactions
                    .Include(t => t.Property)
                    .Where(t => t.BuyerId == user.Id)
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(10)
                    .ToListAsync(),
                RecommendedProperties = await GetRecommendedProperties(user.Id)
            };

            return View(model);
        }

        // GET: Customer/Properties
        public async Task<IActionResult> Properties(
            string propertyType = "",
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int? bedrooms = null,
            string city = "")
        {
            var properties = _context.Properties
                .Where(p => p.Status == "Available" && p.IsVerified)
                .Include(p => p.Images)
                .Include(p => p.Owner)
                .AsQueryable();

            if (!string.IsNullOrEmpty(propertyType))
            {
                properties = properties.Where(p => p.PropertyType == propertyType);
            }

            if (minPrice.HasValue)
            {
                properties = properties.Where(p => p.Price >= minPrice.Value || 
                    (p.RentPerMonth.HasValue && p.RentPerMonth >= minPrice.Value));
            }

            if (maxPrice.HasValue)
            {
                properties = properties.Where(p => p.Price <= maxPrice.Value || 
                    (p.RentPerMonth.HasValue && p.RentPerMonth <= maxPrice.Value));
            }

            if (bedrooms.HasValue)
            {
                properties = properties.Where(p => p.Bedrooms >= bedrooms.Value);
            }

            if (!string.IsNullOrEmpty(city))
            {
                properties = properties.Where(p => p.City.Contains(city));
            }

            var model = await properties
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(model);
        }

        // GET: Customer/PropertyDetails/{id}
        public async Task<IActionResult> PropertyDetails(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Owner)
                .Include(p => p.PropertyAdmin)
                .Include(p => p.HouseAdmin)
                .Include(p => p.Broker)
                .Include(p => p.Images)
                .Include(p => p.LegalDocuments.Where(d => d.IsVerified))
                .Include(p => p.Comments.Where(c => c.IsApproved))
                    .ThenInclude(c => c.User)
                .Include(p => p.Rooms.Where(r => r.IsAvailable && !r.IsOccupied))
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null)
            {
                return NotFound();
            }

            // Get nearby properties for recommendation
            var nearbyProperties = await _context.Properties
                .Where(p => p.Id != id && p.IsVerified && p.Status == "Available" &&
                    Math.Abs(p.Latitude - property.Latitude) < 0.01 &&
                    Math.Abs(p.Longitude - property.Longitude) < 0.01)
                .Include(p => p.Images)
                .Take(4)
                .ToListAsync();

            ViewBag.NearbyProperties = nearbyProperties;

            return View(property);
        }

        // GET: Customer/RentHouse/{id}
        public async Task<IActionResult> RentHouse(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Owner)
                .Include(p => p.Broker)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null || property.Status != "Available")
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var model = new RentHouseViewModel
            {
                PropertyId = property.Id,
                PropertyTitle = property.Title,
                MonthlyRent = property.RentPerMonth ?? 0,
                CustomerId = user.Id,
                CustomerName = user.FullName,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddYears(1)
            };

            return View(model);
        }

        // POST: Customer/RentHouse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RentHouse(RentHouseViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var property = await _context.Properties.FindAsync(model.PropertyId);

                if (property == null)
                {
                    return NotFound();
                }

                // Create transaction
                var transaction = new Transaction
                {
                    PropertyId = model.PropertyId,
                    BuyerId = user.Id,
                    SellerId = property.OwnerId,
                    BrokerId = property.Broker?.UserId,
                    TransactionType = "Rent",
                    Amount = model.TotalAmount,
                    PaymentMethod = model.PaymentMethod,
                    Status = "Pending",
                    Description = $"Rental agreement from {model.StartDate:yyyy-MM-dd} to {model.EndDate:yyyy-MM-dd}",
                    TransactionDate = DateTime.Now,
                    ReferenceNumber = GenerateReferenceNumber()
                };

                _context.Transactions.Add(transaction);

                // Update property status
                property.Status = "Rented";
                property.UpdatedAt = DateTime.Now;

                // Create payment schedule if installment
                if (model.IsInstallment)
                {
                    var monthlyPayment = model.TotalAmount / model.InstallmentMonths;
                    for (int i = 0; i < model.InstallmentMonths; i++)
                    {
                        var paymentSchedule = new PaymentSchedule
                        {
                            TransactionId = transaction.Id,
                            ScheduleType = "Monthly",
                            AmountDue = monthlyPayment,
                            DueDate = model.StartDate.AddMonths(i + 1),
                            InstallmentNumber = i + 1,
                            TotalInstallments = model.InstallmentMonths,
                            Status = i == 0 ? "Pending" : "Upcoming"
                        };

                        _context.PaymentSchedules.Add(paymentSchedule);
                    }
                }
                else
                {
                    // One-time payment
                    var paymentSchedule = new PaymentSchedule
                    {
                        TransactionId = transaction.Id,
                        ScheduleType = "OneTime",
                        AmountDue = model.TotalAmount,
                        DueDate = model.StartDate,
                        InstallmentNumber = 1,
                        TotalInstallments = 1,
                        Status = "Pending"
                    };

                    _context.PaymentSchedules.Add(paymentSchedule);
                }

                await _context.SaveChangesAsync();

                return RedirectToAction("TransactionDetails", new { id = transaction.Id });
            }

            return View(model);
        }

        // GET: Customer/BuyHouse/{id}
        public async Task<IActionResult> BuyHouse(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Owner)
                .Include(p => p.Broker)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null || property.Status != "Available")
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var model = new BuyHouseViewModel
            {
                PropertyId = property.Id,
                PropertyTitle = property.Title,
                PropertyPrice = property.Price,
                CustomerId = user.Id,
                CustomerName = user.FullName,
                PurchaseDate = DateTime.Now
            };

            return View(model);
        }

        // POST: Customer/BuyHouse
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuyHouse(BuyHouseViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var property = await _context.Properties.FindAsync(model.PropertyId);

                if (property == null)
                {
                    return NotFound();
                }

                // Create transaction
                var transaction = new Transaction
                {
                    PropertyId = model.PropertyId,
                    BuyerId = user.Id,
                    SellerId = property.OwnerId,
                    BrokerId = property.Broker?.UserId,
                    TransactionType = "Sale",
                    Amount = model.PurchasePrice,
                    PaymentMethod = model.PaymentMethod,
                    Status = "Pending",
                    Description = $"Property purchase - {model.PaymentTerms}",
                    TransactionDate = model.PurchaseDate,
                    ReferenceNumber = GenerateReferenceNumber()
                };

                _context.Transactions.Add(transaction);

                // Update property status
                property.Status = "Sold";
                property.UpdatedAt = DateTime.Now;

                // Create payment schedule if installment
                if (model.IsInstallment)
                {
                    var monthlyPayment = model.PurchasePrice / model.InstallmentMonths;
                    for (int i = 0; i < model.InstallmentMonths; i++)
                    {
                        var paymentSchedule = new PaymentSchedule
                        {
                            TransactionId = transaction.Id,
                            ScheduleType = "Monthly",
                            AmountDue = monthlyPayment,
                            DueDate = model.PurchaseDate.AddMonths(i + 1),
                            InstallmentNumber = i + 1,
                            TotalInstallments = model.InstallmentMonths,
                            Status = i == 0 ? "Pending" : "Upcoming"
                        };

                        _context.PaymentSchedules.Add(paymentSchedule);
                    }
                }

                await _context.SaveChangesAsync();

                return RedirectToAction("TransactionDetails", new { id = transaction.Id });
            }

            return View(model);
        }

        // GET: Customer/AddComment/{propertyId}
        public async Task<IActionResult> AddComment(int propertyId)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == propertyId);

            if (property == null)
            {
                return NotFound();
            }

            var model = new AddCommentViewModel
            {
                PropertyId = propertyId,
                PropertyTitle = property.Title
            };

            return View(model);
        }

        // POST: Customer/AddComment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(AddCommentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                
                var comment = new Comment
                {
                    PropertyId = model.PropertyId,
                    UserId = user.Id,
                    Content = model.Content,
                    Rating = model.Rating,
                    CreatedAt = DateTime.Now,
                    IsApproved = false // Comments need approval from admin
                };

                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();

                return RedirectToAction("PropertyDetails", new { id = model.PropertyId });
            }

            return View(model);
        }

        // GET: Customer/MyProperties
        public async Task<IActionResult> MyProperties()
        {
            var user = await _userManager.GetUserAsync(User);
            
            var properties = await _context.Properties
                .Where(p => p.Transactions.Any(t => t.BuyerId == user.Id))
                .Include(p => p.Images)
                .Include(p => p.Transactions)
                .ToListAsync();

            return View(properties);
        }

        // GET: Customer/MyPayments
        public async Task<IActionResult> MyPayments(string status = "")
        {
            var user = await _userManager.GetUserAsync(User);
            
            var payments = _context.PaymentSchedules
                .Include(p => p.Transaction)
                    .ThenInclude(t => t.Property)
                .Where(p => p.Transaction.BuyerId == user.Id)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                payments = payments.Where(p => p.Status == status);
            }

            var model = await payments
                .OrderBy(p => p.DueDate)
                .ToListAsync();

            return View(model);
        }

        // GET: Customer/TransactionDetails/{id}
        public async Task<IActionResult> TransactionDetails(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Property)
                .Include(t => t.Seller)
                .Include(t => t.Broker)
                .Include(t => t.PaymentSchedules)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // GET: Customer/MapView
        public async Task<IActionResult> MapView()
        {
            var properties = await _context.Properties
                .Where(p => p.Status == "Available" && p.IsVerified)
                .Select(p => new
                {
                    p.Id,
                    p.Title,
                    p.Latitude,
                    p.Longitude,
                    p.Address,
                    p.Status,
                    p.Price,
                    p.RentPerMonth,
                    p.PropertyType,
                    p.Bedrooms,
                    p.Bathrooms
                })
                .ToListAsync();

            return View(properties);
        }

        // Helper method to get recommended properties
        private async Task<List<Property>> GetRecommendedProperties(string userId)
        {
            // Get user's previous transactions and interests
            var userTransactions = await _context.Transactions
                .Include(t => t.Property)
                .Where(t => t.BuyerId == userId)
                .ToListAsync();

            var userComments = await _context.Comments
                .Include(c => c.Property)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            // Extract preferences
            var preferredPropertyTypes = userTransactions
                .Select(t => t.Property.PropertyType)
                .Distinct()
                .ToList();

            var preferredLocations = userTransactions
                .Select(t => new { t.Property.City, t.Property.Subcity })
                .Distinct()
                .ToList();

            // Get recommendations based on preferences
            var recommendations = await _context.Properties
                .Where(p => p.Status == "Available" && p.IsVerified &&
                    (preferredPropertyTypes.Contains(p.PropertyType) ||
                     preferredLocations.Any(l => l.City == p.City && l.Subcity == p.Subcity)))
                .Include(p => p.Images)
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .ToListAsync();

            return recommendations;
        }

        // Helper method to generate reference number
        private string GenerateReferenceNumber()
        {
            return $"CUST-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}";
        }
    }
}