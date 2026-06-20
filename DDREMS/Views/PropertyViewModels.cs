using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using DireDawaRealEstate.Models;

namespace DireDawaRealEstate.ViewModels
{
    public class PropertyViewModel
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Property Type")]
        public string PropertyType { get; set; }

        [Required]
        [Range(1, 100000000)]
        [Display(Name = "Price (Birr)")]
        public decimal Price { get; set; }

        [Display(Name = "Monthly Rent (Birr)")]
        public decimal? RentPerMonth { get; set; }

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }

        [Required]
        public string Address { get; set; }

        public string City { get; set; } = "Dire Dawa";

        public string Subcity { get; set; }
        public string Woreda { get; set; }

        [Display(Name = "Bedrooms")]
        public int? Bedrooms { get; set; }

        [Display(Name = "Bathrooms")]
        public int? Bathrooms { get; set; }

        [Display(Name = "Size (sqm)")]
        public decimal? SquareMeters { get; set; }

        [Display(Name = "Has Garage")]
        public bool HasGarage { get; set; }

        [Display(Name = "Has Garden")]
        public bool HasGarden { get; set; }

        [Display(Name = "Has Parking")]
        public bool HasParking { get; set; }

        [Display(Name = "Distance to School (meters)")]
        public int? DistanceToSchool { get; set; }

        [Display(Name = "Distance to Hospital (meters)")]
        public int? DistanceToHospital { get; set; }

        [Display(Name = "Distance to Market (meters)")]
        public int? DistanceToMarket { get; set; }

        [Display(Name = "Owner")]
        public string OwnerId { get; set; }

        [Display(Name = "House Admin")]
        public string HouseAdminId { get; set; }

        [Display(Name = "Broker")]
        public int? BrokerId { get; set; }

        [Display(Name = "Property Images")]
        public List<IFormFile> Images { get; set; }
    }

    public class PropertyVerificationViewModel
    {
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }
        public bool HasLegalDocuments { get; set; }
        public bool IsVerified { get; set; }
        public string VerificationNotes { get; set; }
        public List<LegalDocument> Documents { get; set; }
    }

    public class LegalRegistrationViewModel
    {
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }

        [Required]
        [Display(Name = "Document Type")]
        public string DocumentType { get; set; }

        [Required]
        [Display(Name = "Document Number")]
        public string DocumentNumber { get; set; }

        [Required]
        [Display(Name = "Issue Date")]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; }

        [Display(Name = "Expiry Date")]
        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }

        [Display(Name = "Issuing Authority")]
        public string IssuingAuthority { get; set; }

        [Required]
        [Display(Name = "Document File")]
        public IFormFile DocumentFile { get; set; }
    }
}