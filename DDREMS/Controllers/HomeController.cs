using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using DireDawaRealEstate.Data;
using DireDawaRealEstate.Models;
using DireDawaRealEstate.ViewModels;

namespace DireDawaRealEstate.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /
        public async Task<IActionResult> Index()
        {
            var featuredProperties = await _context.Properties
                .Where(p => p.Status == "Available" && p.IsVerified)
                .Include(p => p.Images)
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .ToListAsync();

            var statistics = new
            {
                TotalProperties = await _context.Properties.CountAsync(),
                AvailableProperties = await _context.Properties.CountAsync(p => p.Status == "Available"),
                TotalTransactions = await _context.Transactions.CountAsync(),
                HappyCustomers = await _context.Users.CountAsync(u => u.UserType == "Customer")
            };

            ViewBag.Statistics = statistics;
            
            return View(featuredProperties);
        }

        // GET: /Properties
        public async Task<IActionResult> Properties(
            string search = "",
            string propertyType = "",
            string city = "",
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int? bedrooms = null)
        {
            var properties = _context.Properties
                .Where(p => p.Status == "Available" && p.IsVerified)
                .Include(p => p.Images)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                properties = properties.Where(p => 
                    p.Title.Contains(search) || 
                    p.Description.Contains(search) ||
                    p.Address.Contains(search));
            }

            if (!string.IsNullOrEmpty(propertyType))
            {
                properties = properties.Where(p => p.PropertyType == propertyType);
            }

            if (!string.IsNullOrEmpty(city))
            {
                properties = properties.Where(p => p.City.Contains(city));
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

            var model = await properties
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            ViewBag.SearchTerm = search;
            ViewBag.PropertyType = propertyType;
            ViewBag.City = city;
            ViewBag.MinPrice = minPrice?.ToString();
            ViewBag.MaxPrice = maxPrice?.ToString();
            ViewBag.Bedrooms = bedrooms?.ToString();

            return View(model);
        }

        // GET: /PropertyDetails/{id}
        public async Task<IActionResult> PropertyDetails(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Owner)
                .Include(p => p.Images)
                .Include(p => p.Comments.Where(c => c.IsApproved))
                    .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null)
            {
                return NotFound();
            }

            // Get similar properties
            var similarProperties = await _context.Properties
                .Where(p => p.Id != id && p.PropertyType == property.PropertyType && 
                    p.Status == "Available" && p.IsVerified)
                .Include(p => p.Images)
                .Take(4)
                .ToListAsync();

            ViewBag.SimilarProperties = similarProperties;

            return View(property);
        }

        // GET: /About
        public IActionResult About()
        {
            return View();
        }

        // GET: /Contact
        public IActionResult Contact()
        {
            return View();
        }

        // POST: /Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Here you would typically send an email
                // For now, we'll just show a success message
                ViewBag.SuccessMessage = "Thank you for your message. We will get back to you soon!";
                return View();
            }

            return View(model);
        }

        // GET: /MapView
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
                    p.Price,
                    p.RentPerMonth,
                    p.PropertyType
                })
                .ToListAsync();

            return View(properties);
        }
    }
}