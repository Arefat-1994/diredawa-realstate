using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DireDawaRealEstate.Models
{
    public class Commission
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BrokerId { get; set; }

        [Required]
        public int TransactionId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal CommissionRate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Paid, Cancelled

        public DateTime CalculationDate { get; set; } = DateTime.Now;
        public DateTime? PaymentDate { get; set; }

        // Navigation properties
        [ForeignKey("BrokerId")]
        public BrokerDetail Broker { get; set; }

        [ForeignKey("TransactionId")]
        public Transaction Transaction { get; set; }
    }
}