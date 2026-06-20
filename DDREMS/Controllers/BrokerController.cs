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
    [Authorize(Roles = "Broker")]
    public class BrokerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BrokerController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Broker/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            var brokerDetail = await _context.BrokerDetails
                .FirstOrDefaultAsync(b => b.UserId == user.Id);

            var model = new BrokerDashboardViewModel
            {
                Broker = brokerDetail,
                TotalProperties = await _context.Properties
                    .Where(p => p.BrokerId == brokerDetail.Id)
                    .CountAsync(),
                TotalTransactions = await _context.Transactions
                    .Where(t => t.BrokerId == user.Id)
                    .CountAsync(),
                PendingCommission = await _context.Commissions
                    .Where(c => c.BrokerId == brokerDetail.Id && c.Status == "Pending")
                    .SumAsync(c => c.Amount),
                RecentTransactions = await _context.Transactions
                    .Include(t => t.Property)
                    .Include(t => t.Buyer)
                    .Where(t => t.BrokerId == user.Id)
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(10)
                    .ToListAsync()
            };

            return View(model);
        }

        // GET: Broker/Properties
        public async Task<IActionResult> Properties(string status = "")
        {
            var user = await _userManager.GetUserAsync(User);
            var brokerDetail = await _context.BrokerDetails
                .FirstOrDefaultAsync(b => b.UserId == user.Id);

            var properties = _context.Properties
                .Where(p => p.BrokerId == brokerDetail.Id)
                .Include(p => p.Owner)
                .Include(p => p.PropertyAdmin)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                properties = properties.Where(p => p.Status == status);
            }

            var model = await properties.ToListAsync();
            ViewBag.Status = status;
            return View(model);
        }

        // GET: Broker/PrepareAgreement/{propertyId}
        public async Task<IActionResult> PrepareAgreement(int propertyId, string agreementType = "Sale")
        {
            var property = await _context.Properties
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == propertyId);

            if (property == null)
            {
                return NotFound();
            }

            var customers = await _userManager.Users
                .Where(u => u.UserType == "Customer")
                .ToListAsync();

            var model = new AgreementViewModel
            {
                PropertyId = propertyId,
                PropertyTitle = property.Title,
                AgreementType = agreementType,
                SellerId = property.OwnerId,
                Customers = customers.Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = c.Id,
                    Text = $"{c.FullName} ({c.Email})"
                }).ToList(),
                AgreementDate = DateTime.Now,
                // Set default terms based on agreement type
                Terms = agreementType == "Sale" ? 
                    "Full payment upon signing. Property transfer within 30 days." :
                    "Monthly rental payment. Security deposit required."
            };

            return View(model);
        }

        // POST: Broker/PrepareAgreement
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PrepareAgreement(AgreementViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var brokerDetail = await _context.BrokerDetails
                    .FirstOrDefaultAsync(b => b.UserId == user.Id);

                // Create transaction
                var transaction = new Transaction
                {
                    PropertyId = model.PropertyId,
                    BuyerId = model.BuyerId,
                    SellerId = model.SellerId,
                    BrokerId = user.Id,
                    TransactionType = model.AgreementType,
                    Amount = model.Amount,
                    PaymentMethod = model.PaymentMethod,
                    Status = "Pending",
                    Description = model.Terms,
                    TransactionDate = model.AgreementDate,
                    ReferenceNumber = GenerateReferenceNumber()
                };

                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();

                // Update property status
                var property = await _context.Properties.FindAsync(model.PropertyId);
                property.Status = model.AgreementType == "Sale" ? "Sold" : "Rented";
                property.UpdatedAt = DateTime.Now;

                // Calculate commission
                var commission = new Commission
                {
                    BrokerId = brokerDetail.Id,
                    TransactionId = transaction.Id,
                    Amount = model.Amount * (brokerDetail.CommissionRate / 100),
                    CommissionRate = brokerDetail.CommissionRate,
                    Status = "Pending",
                    CalculationDate = DateTime.Now
                };

                _context.Commissions.Add(commission);

                // Create legal document record
                var legalDocument = new LegalDocument
                {
                    PropertyId = model.PropertyId,
                    DocumentType = $"{model.AgreementType} Agreement",
                    DocumentNumber = transaction.ReferenceNumber,
                    IssueDate = DateTime.Now,
                    IssuingAuthority = "Dire Dawa Real Estate System",
                    IsVerified = false
                };

                // Handle agreement file upload
                if (model.AgreementFile != null && model.AgreementFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine("wwwroot", "uploads", "agreements");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.AgreementFile.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.AgreementFile.CopyToAsync(fileStream);
                    }

                    legalDocument.DocumentUrl = $"/uploads/agreements/{uniqueFileName}";
                }

                _context.LegalDocuments.Add(legalDocument);

                await _context.SaveChangesAsync();

                return RedirectToAction("AgreementDetails", new { id = transaction.Id });
            }

            return View(model);
        }

        // GET: Broker/LegalRegistration/{propertyId}
        public async Task<IActionResult> LegalRegistration(int propertyId)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == propertyId);

            if (property == null)
            {
                return NotFound();
            }

            var model = new BrokerLegalRegistrationViewModel
            {
                PropertyId = propertyId,
                PropertyTitle = property.Title
            };

            return View(model);
        }

        // POST: Broker/LegalRegistration
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LegalRegistration(BrokerLegalRegistrationViewModel model)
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
                    IssuingAuthority = model.IssuingAuthority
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

        // GET: Broker/Commissions
        public async Task<IActionResult> Commissions(string status = "")
        {
            var user = await _userManager.GetUserAsync(User);
            var brokerDetail = await _context.BrokerDetails
                .FirstOrDefaultAsync(b => b.UserId == user.Id);

            var commissions = _context.Commissions
                .Include(c => c.Transaction)
                    .ThenInclude(t => t.Property)
                .Where(c => c.BrokerId == brokerDetail.Id)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                commissions = commissions.Where(c => c.Status == status);
            }

            var model = await commissions
                .OrderByDescending(c => c.CalculationDate)
                .ToListAsync();

            return View(model);
        }

        // GET: Broker/AgreementDetails/{id}
        public async Task<IActionResult> AgreementDetails(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.Property)
                .Include(t => t.Buyer)
                .Include(t => t.Seller)
                .Include(t => t.Broker)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // GET: Broker/PropertyDetails/{id}
        public async Task<IActionResult> PropertyDetails(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Owner)
                .Include(p => p.PropertyAdmin)
                .Include(p => p.HouseAdmin)
                .Include(p => p.Images)
                .Include(p => p.LegalDocuments)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null)
            {
                return NotFound();
            }

            return View(property);
        }

        // Helper method to generate reference number
        private string GenerateReferenceNumber()
        {
            return $"DDRE-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}