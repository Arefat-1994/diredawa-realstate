using System;
using System.Collections.Generic;
using DireDawaRealEstate.Models;

namespace DireDawaRealEstate.ViewModels
{
    public class CustomerDashboardViewModel
    {
        public int RentedProperties { get; set; }
        public int PurchasedProperties { get; set; }
        public int ActivePayments { get; set; }
        public List<Transaction> RecentTransactions { get; set; }
        public List<Property> RecommendedProperties { get; set; }
    }

    public class BrokerDashboardViewModel
    {
        public BrokerDetail Broker { get; set; }
        public int TotalProperties { get; set; }
        public int TotalTransactions { get; set; }
        public decimal PendingCommission { get; set; }
        public List<Transaction> RecentTransactions { get; set; }
    }

    public class HouseAdminDashboardViewModel
    {
        public int TotalProperties { get; set; }
        public int OccupiedRooms { get; set; }
        public int AvailableRooms { get; set; }
        public List<Comment> RecentComments { get; set; }
    }

    public class PropertyReportViewModel
    {
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int AvailableRooms { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Transaction> Transactions { get; set; }
        public double RoomOccupancyRate { get; set; }
    }

    public class PropertyAdminDashboardViewModel
    {
        public int TotalProperties { get; set; }
        public int PendingVerifications { get; set; }
        public int VerifiedProperties { get; set; }
        public List<Comment> RecentComments { get; set; }
    }
}