using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using DireDawaRealEstate.Models;
using DireDawaRealEstate.ViewModels;
using DireDawaRealEstate.Data;

namespace DireDawaRealEstate.Controllers
{
    [Authorize(Roles = "SystemAdmin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalProperties = await _context.Properties.CountAsync(),
                TotalTransactions = await _context.Transactions.CountAsync(),
                PendingBrokers = await _context.BrokerDetails.CountAsync(b => b.Status == "Pending"),
                RecentUsers = await _userManager.Users
                    .OrderByDescending(u => u.RegistrationDate)
                    .Take(10)
                    .ToListAsync(),
                RecentTransactions = await _context.Transactions
                    .Include(t => t.Property)
                    .Include(t => t.Buyer)
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(10)
                    .ToListAsync()
            };

            return View(model);
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users(string search = "", string userType = "")
        {
            var users = _userManager.Users.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                users = users.Where(u => 
                    u.FullName.Contains(search) || 
                    u.Email.Contains(search) || 
                    u.PhoneNumber.Contains(search));
            }

            if (!string.IsNullOrEmpty(userType))
            {
                users = users.Where(u => u.UserType == userType);
            }

            var model = await users.ToListAsync();
            return View(model);
        }

        // GET: Admin/UserDetails/{id}
        public async Task<IActionResult> UserDetails(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            var userProperties = await _context.Properties
                .Where(p => p.OwnerId == id || p.PropertyAdminId == id || p.HouseAdminId == id)
                .ToListAsync();

            var model = new UserDetailsViewModel
            {
                User = user,
                Roles = roles,
                Properties = userProperties
            };

            return View(model);
        }

        // POST: Admin/ToggleUserStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.IsActive = !user.IsActive;
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                return RedirectToAction("UserDetails", new { id });
            }

            return RedirectToAction("Users");
        }

        // GET: Admin/BrokerApprovals
        public async Task<IActionResult> BrokerApprovals()
        {
            var pendingBrokers = await _context.BrokerDetails
                .Include(b => b.User)
                .Where(b => b.Status == "Pending")
                .ToListAsync();

            return View(pendingBrokers);
        }

        // POST: Admin/ApproveBroker
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveBroker(int id)
        {
            var broker = await _context.BrokerDetails
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (broker == null)
            {
                return NotFound();
            }

            broker.Status = "Approved";
            broker.ApprovalDate = DateTime.Now;
            broker.ApprovedBy = User.Identity.Name;

            broker.User.IsVerified = true;

            await _context.SaveChangesAsync();

            return RedirectToAction("BrokerApprovals");
        }

        // POST: Admin/RejectBroker
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectBroker(int id, string reason)
        {
            var broker = await _context.BrokerDetails
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (broker == null)
            {
                return NotFound();
            }

            broker.Status = "Rejected";
            broker.User.IsVerified = false;

            await _context.SaveChangesAsync();

            // Send rejection email or notification here

            return RedirectToAction("BrokerApprovals");
        }

        // GET: Admin/AddPropertyAdmin
        public IActionResult AddPropertyAdmin()
        {
            return View();
        }

        // POST: Admin/AddPropertyAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPropertyAdmin(AddUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    UserType = "PropertyAdmin",
                    Address = model.Address,
                    IsActive = true,
                    IsVerified = true,
                    RegistrationDate = DateTime.Now
                };

                // Generate a random password
                var password = GenerateRandomPassword();
                
                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "PropertyAdmin");

                    // Send email with credentials
                    // Implement email sending logic here

                    ViewBag.SuccessMessage = $"Property Admin added successfully. Password: {password}";
                    return View();
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        // GET: Admin/AddHouseAdmin
        public IActionResult AddHouseAdmin()
        {
            return View();
        }

        // POST: Admin/AddHouseAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddHouseAdmin(AddUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    UserType = "HouseAdmin",
                    Address = model.Address,
                    IsActive = true,
                    IsVerified = true,
                    RegistrationDate = DateTime.Now
                };

                var password = GenerateRandomPassword();
                
                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "HouseAdmin");

                    // Send email with credentials
                    // Implement email sending logic here

                    ViewBag.SuccessMessage = $"House Admin added successfully. Password: {password}";
                    return View();
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        // GET: Admin/Reports
        public async Task<IActionResult> Reports(DateTime? startDate, DateTime? endDate)
        {
            startDate ??= DateTime.Now.AddMonths(-1);
            endDate ??= DateTime.Now;

            var report = new ReportViewModel
            {
                StartDate = startDate.Value,
                EndDate = endDate.Value,
                TotalRevenue = await _context.Transactions
                    .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
                    .SumAsync(t => t.Amount),
                TotalPropertiesAdded = await _context.Properties
                    .Where(p => p.CreatedAt >= startDate && p.CreatedAt <= endDate)
                    .CountAsync(),
                TotalUsersRegistered = await _userManager.Users
                    .Where(u => u.RegistrationDate >= startDate && u.RegistrationDate <= endDate)
                    .CountAsync(),
                MonthlyTransactions = await _context.Transactions
                    .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
                    .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                    .Select(g => new MonthlyTransaction
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        Count = g.Count(),
                        TotalAmount = g.Sum(t => t.Amount)
                    })
                    .ToListAsync()
            };

            return View(report);
        }

        // Helper method to generate random password
        private string GenerateRandomPassword()
        {
            var options = new PasswordOptions
            {
                RequiredLength = 8,
                RequiredUniqueChars = 4,
                RequireDigit = true,
                RequireLowercase = true,
                RequireNonAlphanumeric = true,
                RequireUppercase = true
            };

            string[] randomChars = new[] {
                "ABCDEFGHJKLMNOPQRSTUVWXYZ",
                "abcdefghijkmnopqrstuvwxyz",
                "0123456789",
                "!@$?_-"
            };

            Random rand = new Random();
            List<char> chars = new List<char>();

            chars.Insert(rand.Next(0, chars.Count),
                randomChars[0][rand.Next(0, randomChars[0].Length)]);

            chars.Insert(rand.Next(0, chars.Count),
                randomChars[1][rand.Next(0, randomChars[1].Length)]);

            chars.Insert(rand.Next(0, chars.Count),
                randomChars[2][rand.Next(0, randomChars[2].Length)]);

            chars.Insert(rand.Next(0, chars.Count),
                randomChars[3][rand.Next(0, randomChars[3].Length)]);

            for (int i = chars.Count; i < options.RequiredLength
                || chars.Distinct().Count() < options.RequiredUniqueChars; i++)
            {
                string rcs = randomChars[rand.Next(0, randomChars.Length)];
                chars.Insert(rand.Next(0, chars.Count),
                    rcs[rand.Next(0, rcs.Length)]);
            }

            return new string(chars.ToArray());
        }
    }
}