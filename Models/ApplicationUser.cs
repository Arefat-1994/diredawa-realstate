using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace DireDawaRealEstate.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [StringLength(50)]
        public string UserType { get; set; } // SystemAdmin, PropertyAdmin, HouseAdmin, Broker, Customer

        [StringLength(500)]
        public string Address { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsVerified { get; set; } = false;

        // Broker specific fields
        public string LicenseNumber { get; set; }
        public string BrokerageFirm { get; set; }
        public DateTime? LicenseExpiry { get; set; }

        // Navigation properties
        public ICollection<Property> Properties { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<Comment> Comments { get; set; }
    }
}