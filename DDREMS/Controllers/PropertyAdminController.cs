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
    [Authorize(Roles = "PropertyAdmin")]
    public class PropertyAdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PropertyAdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: PropertyAdmin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            var model = new PropertyAdminDashboardViewModel
            {
                TotalProperties = await _context.Properties
                    .Where(p => p.PropertyAdminId == user.Id)
                    .CountAsync(),
                PendingVerifications = await _context.Properties
                    .Where(p => p.PropertyAdminId == user.Id && !p.IsVerified)
                    .CountAsync(),
                VerifiedProperties = await _context.Properties
                    .Where(p => p.PropertyAdminId == user.Id && p.IsVerified)
                    .CountAsync(),
                RecentComments = await _context.Comments
                    .Include(c => c.Property)
                    .Include(c => c.User)
                    .Where(c => c.Property.PropertyAdminId == user.Id)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(10)
                    .ToListAsync()
            };

            return View(model);
        }

        // GET: PropertyAdmin/Properties
        public async Task<IActionResult> Properties(string status = "")
        {
            var user = await _userManager.GetUserAsync(User);
            var properties = _context.Properties
                .Where(p => p.PropertyAdminId == user.Id)
                .Include(p => p.Owner)
                .Include(p => p.HouseAdmin)
                .Include(p => p.Broker)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                properties = properties.Where(p => p.Status == status);
            }

            var model = await properties.ToListAsync();
            ViewBag.Status = status;
            return View(model);
        }

        // GET: PropertyAdmin/RegisterSite
        public IActionResult RegisterSite()
        {
            var model = new PropertyViewModel();
            return View(model);
        }

        // POST: PropertyAdmin/RegisterSite
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterSite(PropertyViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                
                var property = new Property
                {
                    Title = model.Title,
                    Description = model.Description,
                    PropertyType = model.PropertyType,
                    Status = "Available",
                    Price = model.Price,
                    RentPerMonth = model.RentPerMonth,
                    Latitude = model.Latitude,
                    Longitude = model.Longitude,
                    Address = model.Address,
                    City = model.City,
                    Subcity = model.Subcity,
                    Woreda = model.Woreda,
                    Bedrooms = model.Bedrooms,
                    Bathrooms = model.Bathrooms,
                    SquareMeters = model.SquareMeters,
                    HasGarage = model.HasGarage,
                    HasGarden = model.HasGarden,
                    HasParking = model.HasParking,
                    DistanceToSchool = model.DistanceToSchool,
                    DistanceToHospital = model.DistanceToHospital,
                    DistanceToMarket = model.DistanceToMarket,
                    OwnerId = model.OwnerId,
                    PropertyAdminId = user.Id,
                    HouseAdminId = model.HouseAdminId,
                    BrokerId = model.BrokerId,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Properties.Add(property);
                await _context.SaveChangesAsync();

                // If owner is not set, set current user as owner
                if (string.IsNullOrEmpty(property.OwnerId))
                {
                    property.OwnerId = user.Id;
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction("PropertyDetails", new { id = property.Id });
            }

            return View(model);
        }

        // GET: PropertyAdmin/LegalRegistration/{propertyId}
        public async Task<IActionResult> LegalRegistration(int propertyId)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == propertyId);

            if (property == null)
            {
                return NotFound();
            }

            var model = new LegalRegistrationViewModel
            {
                PropertyId = propertyId,
                PropertyTitle = property.Title
            };

            return View(model);
        }

        // POST: PropertyAdmin/LegalRegistration
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LegalRegistration(LegalRegistrationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var legalDocument = new LegalDocument
                {
                    PropertyId = model.PropertyId,
                    DocumentType = model.DocumentType,
                    DocumentNumber = model.DocumentNumber,
                    IssueDate = model.IssueDate,
                    ExpiryDate = model.ExpiryDate,
                    IssuingAuthority = model.IssuingAuthority,
                    IsVerified = true,
                    VerificationDate = DateTime.Now,
                    VerifiedBy = User.Identity.Name
                };

                // Handle file upload
                if (model.DocumentFile != null && model.DocumentFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine("wwwroot", "uploads", "legal-documents");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.DocumentFile.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.DocumentFile.CopyToAsync(fileStream);
                    }

                    legalDocument.DocumentUrl = $"/uploads/legal-documents/{uniqueFileName}";
                }

                _context.LegalDocuments.Add(legalDocument);
                await _context.SaveChangesAsync();

                return RedirectToAction("PropertyDetails", new { id = model.PropertyId });
            }

            return View(model);
        }

        // GET: PropertyAdmin/ViewComments/{propertyId}
        public async Task<IActionResult> ViewComments(int propertyId)
        {
            var comments = await _context.Comments
                .Include(c => c.User)
                .Where(c => c.PropertyId == propertyId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == propertyId);

            ViewBag.PropertyTitle = property?.Title;
            ViewBag.PropertyId = propertyId;

            return View(comments);
        }

        // POST: PropertyAdmin/ApproveComment/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveComment(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            comment.IsApproved = true;
            await _context.SaveChangesAsync();

            return RedirectToAction("ViewComments", new { propertyId = comment.PropertyId });
        }

        // GET: PropertyAdmin/VerifyProperty/{id}
        public async Task<IActionResult> VerifyProperty(int id)
        {
            var property = await _context.Properties
                .Include(p => p.LegalDocuments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null)
            {
                return NotFound();
            }

            var model = new PropertyVerificationViewModel
            {
                PropertyId = property.Id,
                PropertyTitle = property.Title,
                HasLegalDocuments = property.LegalDocuments.Any(),
                Documents = property.LegalDocuments.ToList()
            };

            return View(model);
        }

        // POST: PropertyAdmin/VerifyProperty
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyProperty(PropertyVerificationViewModel model)
        {
            var property = await _context.Properties.FindAsync(model.PropertyId);
            if (property == null)
            {
                return NotFound();
            }

            property.IsVerified = model.IsVerified;
            property.VerificationDate = DateTime.Now;
            property.VerifiedBy = User.Identity.Name;

            if (!string.IsNullOrEmpty(model.VerificationNotes))
            {
                // Add verification notes as a comment
                var comment = new Comment
                {
                    PropertyId = property.Id,
                    UserId = (await _userManager.GetUserAsync(User)).Id,
                    Content = $"Verification: {model.VerificationNotes}",
                    CreatedAt = DateTime.Now,
                    IsApproved = true
                };

                _context.Comments.Add(comment);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("PropertyDetails", new { id = property.Id });
        }

        // GET: PropertyAdmin/PropertyDetails/{id}
        public async Task<IActionResult> PropertyDetails(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Owner)
                .Include(p => p.PropertyAdmin)
                .Include(p => p.HouseAdmin)
                .Include(p => p.Broker)
                .Include(p => p.Images)
                .Include(p => p.LegalDocuments)
                .Include(p => p.Rooms)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null)
            {
                return NotFound();
            }

            return View(property);
        }

        // GET: PropertyAdmin/MapView
        public async Task<IActionResult> MapView()
        {
            var user = await _userManager.GetUserAsync(User);
            var properties = await _context.Properties
                .Where(p => p.PropertyAdminId == user.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Title,
                    p.Latitude,
                    p.Longitude,
                    p.Address,
                    p.Status,
                    p.Price,
                    p.PropertyType
                })
                .ToListAsync();

            return View(properties);
        }
    }
}