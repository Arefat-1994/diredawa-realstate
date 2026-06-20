using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DireDawaRealEstate.Models
{
    public class LegalDocument
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PropertyId { get; set; }

        [Required]
        [StringLength(100)]
        public string DocumentType { get; set; } // Title Deed, Sale Agreement, Rent Agreement, etc.

        [Required]
        [StringLength(500)]
        public string DocumentUrl { get; set; }

        [StringLength(100)]
        public string DocumentNumber { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }

        [StringLength(500)]
        public string IssuingAuthority { get; set; }

        public bool IsVerified { get; set; } = false;
        public DateTime? VerificationDate { get; set; }
        public string VerifiedBy { get; set; }

        // Navigation property
        [ForeignKey("PropertyId")]
        public Property Property { get; set; }
    }
}