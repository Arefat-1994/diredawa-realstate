using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using DireDawaRealEstate.Models;
using System.Collections.Generic;

namespace DireDawaRealEstate.ViewModels
{
    public class AddCommentViewModel
    {
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }

        [Required]
        public string Content { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; } = 5;
    }

    public class BrokerLegalRegistrationViewModel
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

    public class ContactViewModel
    {
        [Required]
        [Display(Name = "Your Name")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Message")]
        public string Message { get; set; }
    }

    public class AllocateRoomViewModel
    {
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }
        public List<Room> AvailableRooms { get; set; }
        public List<SelectListItem> Customers { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required]
        [Display(Name = "Customer")]
        public string CustomerId { get; set; }

        [Required]
        [Display(Name = "Rent Amount")]
        public decimal RentAmount { get; set; }

        public bool IsInstallment { get; set; }
        public int InstallmentMonths { get; set; } = 1;
    }

    public class SubmitCommentViewModel
    {
        public int PropertyId { get; set; }

        [Required]
        public string Content { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; } = 5;
    }

    public class RoomViewModel
    {
        public int PropertyId { get; set; }

        [Required]
        public string RoomNumber { get; set; }

        [Required]
        public string RoomType { get; set; }

        [Required]
        public decimal RoomPrice { get; set; }

        public string Description { get; set; }
        public decimal Size { get; set; }
    }

    public class VacateRoomViewModel
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string PropertyTitle { get; set; }
        public string OccupiedBy { get; set; }
    }
}