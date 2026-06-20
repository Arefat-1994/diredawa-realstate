using System.Collections.Generic;
using DireDawaRealEstate.Models;

namespace DireDawaRealEstate.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalProperties { get; set; }
        public int TotalTransactions { get; set; }
        public int PendingBrokers { get; set; }
        public List<ApplicationUser> RecentUsers { get; set; }
        public List<Transaction> RecentTransactions { get; set; }
    }

    public class UserDetailsViewModel
    {
        public ApplicationUser User { get; set; }
        public IList<string> Roles { get; set; }
        public List<Property> Properties { get; set; }
    }

    public class AddUserViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
    }

    public class ReportViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPropertiesAdded { get; set; }
        public int TotalUsersRegistered { get; set; }
        public List<MonthlyTransaction> MonthlyTransactions { get; set; }
    }

    public class MonthlyTransaction
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int Count { get; set; }
        public decimal TotalAmount { get; set; }
    }
}