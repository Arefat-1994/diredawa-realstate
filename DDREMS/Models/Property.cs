using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DireDawaRealEstate.Models
{
    public class Property
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [StringLength(50)]
        public string PropertyType { get; set; } // House, Apartment, Commercial, Land

        [Required]
        [StringLength(50)]
        public string Status { get; set; } // Available, Rented, Sold, Pending

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? RentPerMonth { get; set; }

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        [Required]
        [StringLength(255)]
        public string Address { get; set; }

        [StringLength(100)]
        public string City { get; set; } = "Dire Dawa";

        [StringLength(100)]
        public string Subcity { get; set; }

        [StringLength(100)]
        public string Woreda { get; set; }

        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public decimal? SquareMeters { get; set; }

        public bool HasGarage { get; set; }
        public bool HasGarden { get; set; }
        public bool HasParking { get; set; }

        // Proximity to services (in meters)
        public int? DistanceToSchool { get; set; }
        public int? DistanceToHospital { get; set; }
        public int? DistanceToMarket { get; set; }

        public bool IsVerified { get; set; } = false;
        public DateTime VerificationDate { get; set; }
        public string VerifiedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Foreign keys
        public string OwnerId { get; set; }
        public string PropertyAdminId { get; set; }
        public string HouseAdminId { get; set; }
        public int? BrokerId { get; set; }

        // Navigation properties
        [ForeignKey("OwnerId")]
        public ApplicationUser Owner { get; set; }

        [ForeignKey("PropertyAdminId")]
        public ApplicationUser PropertyAdmin { get; set; }

        [ForeignKey("HouseAdminId")]
        public ApplicationUser HouseAdmin { get; set; }

        [ForeignKey("BrokerId")]
        public BrokerDetail Broker { get; set; }

        public ICollection<PropertyImage> Images { get; set; }
        public ICollection<Room> Rooms { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<Comment> Comments { get; set; }
        public ICollection<PaymentSchedule> PaymentSchedules { get; set; }
        public ICollection<LegalDocument> LegalDocuments { get; set; }
    }
}