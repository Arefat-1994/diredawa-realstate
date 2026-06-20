using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DireDawaRealEstate.Models
{
    public class PaymentSchedule
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TransactionId { get; set; }

        [Required]
        [StringLength(50)]
        public string ScheduleType { get; set; } // Monthly, Quarterly, Yearly, Custom

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountDue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; } = 0;

        public DateTime DueDate { get; set; }
        public DateTime? PaymentDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Paid, Overdue, Cancelled

        public int InstallmentNumber { get; set; }
        public int TotalInstallments { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        // Navigation property
        [ForeignKey("TransactionId")]
        public Transaction Transaction { get; set; }
    }
}