using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DireDawaRealEstate.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string TransactionType { get; set; } // Sale, Rent, Commission

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; } // Bank Transfer, Cash, Mobile Money

        [StringLength(50)]
        public string Status { get; set; } // Pending, Completed, Failed, Refunded

        [StringLength(500)]
        public string Description { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public DateTime? PaymentDate { get; set; }

        [StringLength(100)]
        public string ReferenceNumber { get; set; }

        // Foreign keys
        public int PropertyId { get; set; }
        public string BuyerId { get; set; }
        public string SellerId { get; set; }
        public string BrokerId { get; set; }

        // Navigation properties
        [ForeignKey("PropertyId")]
        public Property Property { get; set; }

        [ForeignKey("BuyerId")]
        public ApplicationUser Buyer { get; set; }

        [ForeignKey("SellerId")]
        public ApplicationUser Seller { get; set; }

        [ForeignKey("BrokerId")]
        public ApplicationUser Broker { get; set; }

        public ICollection<PaymentSchedule> PaymentSchedules { get; set; }
    }
}