using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DireDawaRealEstate.Models
{
    /// <summary>
    /// Represents a broker and their metadata.
    /// </summary>
    public class BrokerDetail
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; }

        [Required]
        [StringLength(200)]
        public string Email { get; set; }

        [StringLength(50)]
        public string PhoneNumber { get; set; }

        public string LicenseNumber { get; set; }

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public List<Property> Properties { get; set; } = new List<Property>();
        public List<Commission> Commissions { get; set; } = new List<Commission>();
    }
}