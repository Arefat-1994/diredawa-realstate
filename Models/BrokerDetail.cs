using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DireDawaRealEstate.Models
{
    public class BrokerDetail
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string LicenseNumber { get; set; }

        [StringLength(200)]
        public string BrokerageFirm { get; set; }

        public DateTime LicenseIssueDate { get; set; }
        public DateTime LicenseExpiryDate { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal CommissionRate { get; set; } = 2.5m; // Default commission rate

        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Suspended

        public DateTime ApprovalDate { get; set; }
        public string ApprovedBy { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCommissionEarned { get; set; }

        public int TotalTransactions { get; set; }
        public int SuccessfulTransactions { get; set; }

        // Navigation property
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        public ICollection<Property> Properties { get; set; }
        public ICollection<Commission> Commissions { get; set; }
    }
}