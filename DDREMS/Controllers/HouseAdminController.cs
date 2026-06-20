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
    [Authorize(Roles = "HouseAdmin")]
    public class HouseAdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HouseAdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: HouseAdmin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            var model = new HouseAdminDashboardViewModel
            {
                TotalProperties = await _context.Properties
                    .Where(p => p.HouseAdminId == user.Id)
                    .CountAsync(),
                OccupiedRooms = await _context.Rooms
                    .Where(r => r.Property.HouseAdminId == user.Id && r.IsOccupied)
                    .CountAsync(),
                AvailableRooms = await _context.Rooms
                    .Where(r => r.Property.HouseAdminId == user.Id && r.IsAvailable && !r.IsOccupied)
                    .CountAsync(),
                RecentComments = await _context.Comments
                    .Include(c => c.Property)
                    .Include(c => c.User)
                    .Where(c => c.Property.HouseAdminId == user.Id)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(10)
                    .ToListAsync()
            };

            return View(model);
        }

        // GET: HouseAdmin/Properties
        public async Task<IActionResult> Properties()
        {
            var user = await _userManager.GetUserAsync(User);
            var properties = await _context.Properties
                .Where(p => p.HouseAdminId == user.Id)
                .Include(p => p.Owner)
                .Include(p => p.PropertyAdmin)
                .Include(p => p.Rooms)
                .ToListAsync();

            return View(properties);
        }

        // GET: HouseAdmin/AllocateRoom/{propertyId}
        public async Task<IActionResult> AllocateRoom(int propertyId)
        {
            var property = await _context.Properties
                .Include(p => p.Rooms)
                .FirstOrDefaultAsync(p => p.Id == propertyId);

            if (property == null)
            {
                return NotFound();
            }

            var availableRooms = property.Rooms
                .Where(r => r.IsAvailable && !r.IsOccupied)
                .ToList();

            var customers = await _userManager.Users
                .Where(u => u.UserType == "Customer")
                .ToListAsync();

            var model = new AllocateRoomViewModel
            {
                PropertyId = propertyId,
                PropertyTitle = property.Title,
                AvailableRooms = availableRooms,
                Customers = customers.Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = c.Id,
                    Text = $"{c.FullName} ({c.Email})"
                }).ToList()
            };

            return View(model);
        }

        // POST: HouseAdmin/AllocateRoom
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AllocateRoom(AllocateRoomViewModel model)
        {
            if (ModelState.IsValid)
            {
                var room = await _context.Rooms.FindAsync(model.RoomId);
                if (room == null)
                {
                    return NotFound();
                }

                room.IsOccupied = true;
                room.OccupiedByUserId = model.CustomerId;
                room.IsAvailable = false;

                // Create a transaction for rent payment
                var transaction = new Transaction
                {
                    PropertyId = model.PropertyId,
                    BuyerId = model.CustomerId,
                    SellerId = (await _userManager.GetUserAsync(User)).Id,
                    TransactionType = "Rent",
                    Amount = model.RentAmount,
                    Status = "Pending",
                    Description = $"Room allocation - Room {room.RoomNumber}",
                    TransactionDate = DateTime.Now
                };

                _context.Transactions.Add(transaction);

                // If installment payment, create payment schedule
                if (model.IsInstallment)
                {
                    var paymentSchedule = new PaymentSchedule
                    {
                        TransactionId = transaction.Id,
                        ScheduleType = "Monthly",
                        AmountDue = model.RentAmount / model.InstallmentMonths,
                        DueDate = DateTime.Now.AddMonths(1),
                        InstallmentNumber = 1,
                        TotalInstallments = model.InstallmentMonths,
                        Status = "Pending"
                    };

                    _context.PaymentSchedules.Add(paymentSchedule);
                }

                await _context.SaveChangesAsync();

                return RedirectToAction("RoomDetails", new { id = room.Id });
            }

            return View(model);
        }

        // GET: HouseAdmin/GeneratePropertyReport/{propertyId}
        public async Task<IActionResult> GeneratePropertyReport(int propertyId, DateTime? startDate, DateTime? endDate)
        {
            startDate ??= DateTime.Now.AddMonths(-1);
            endDate ??= DateTime.Now;

            var property = await _context.Properties
                .Include(p => p.Rooms)
                .Include(p => p.Transactions)
                .FirstOrDefaultAsync(p => p.Id == propertyId);

            if (property == null)
            {
                return NotFound();
            }

            var report = new PropertyReportViewModel
            {
                PropertyId = propertyId,
                PropertyTitle = property.Title,
                StartDate = startDate.Value,
                EndDate = endDate.Value,
                TotalRooms = property.Rooms.Count,
                OccupiedRooms = property.Rooms.Count(r => r.IsOccupied),
                AvailableRooms = property.Rooms.Count(r => r.IsAvailable && !r.IsOccupied),
                TotalRevenue = property.Transactions
                    .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
                    .Sum(t => t.Amount),
                Transactions = property.Transactions
                    .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
                    .OrderByDescending(t => t.TransactionDate)
                    .ToList(),
                RoomOccupancyRate = property.Rooms.Count > 0 ? 
                    (double)property.Rooms.Count(r => r.IsOccupied) / property.Rooms.Count * 100 : 0
            };

            return View(report);
        }

        // POST: HouseAdmin/SubmitComment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitComment(SubmitCommentViewModel model)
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
                    IsApproved = false // Comments from house admin need approval from property admin
                };

                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();

                return RedirectToAction("PropertyDetails", new { id = model.PropertyId });
            }

            return View(model);
        }

        // GET: HouseAdmin/RoomDetails/{id}
        public async Task<IActionResult> RoomDetails(int id)
        {
            var room = await _context.Rooms
                .Include(r => r.Property)
                .Include(r => r.OccupiedBy)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
            {
                return NotFound();
            }

            return View(room);
        }

        // GET: HouseAdmin/ManageRooms/{propertyId}
        public async Task<IActionResult> ManageRooms(int propertyId)
        {
            var property = await _context.Properties
                .Include(p => p.Rooms)
                .FirstOrDefaultAsync(p => p.Id == propertyId);

            if (property == null)
            {
                return NotFound();
            }

            return View(property);
        }

        // GET: HouseAdmin/AddRoom/{propertyId}
        public IActionResult AddRoom(int propertyId)
        {
            var model = new RoomViewModel
            {
                PropertyId = propertyId
            };

            return View(model);
        }

        // POST: HouseAdmin/AddRoom
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRoom(RoomViewModel model)
        {
            if (ModelState.IsValid)
            {
                var room = new Room
                {
                    PropertyId = model.PropertyId,
                    RoomNumber = model.RoomNumber,
                    RoomType = model.RoomType,
                    RoomPrice = model.RoomPrice,
                    Description = model.Description,
                    Size = model.Size,
                    IsAvailable = true,
                    IsOccupied = false
                };

                _context.Rooms.Add(room);
                await _context.SaveChangesAsync();

                return RedirectToAction("ManageRooms", new { propertyId = model.PropertyId });
            }

            return View(model);
        }

        // GET: HouseAdmin/VacateRoom/{roomId}
        public async Task<IActionResult> VacateRoom(int roomId)
        {
            var room = await _context.Rooms
                .Include(r => r.Property)
                .Include(r => r.OccupiedBy)
                .FirstOrDefaultAsync(r => r.Id == roomId);

            if (room == null)
            {
                return NotFound();
            }

            var model = new VacateRoomViewModel
            {
                RoomId = room.Id,
                RoomNumber = room.RoomNumber,
                PropertyTitle = room.Property.Title,
                OccupiedBy = room.OccupiedBy?.FullName
            };

            return View(model);
        }

        // POST: HouseAdmin/VacateRoom
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VacateRoom(VacateRoomViewModel model)
        {
            var room = await _context.Rooms.FindAsync(model.RoomId);
            if (room == null)
            {
                return NotFound();
            }

            room.IsOccupied = false;
            room.OccupiedByUserId = null;
            room.IsAvailable = true;

            await _context.SaveChangesAsync();

            return RedirectToAction("RoomDetails", new { id = room.Id });
        }
    }
}