using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DireDawaRealEstate.ViewModels
{
    public class AgreementViewModel
    {
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }

        [Required]
        [Display(Name = "Agreement Type")]
        public string AgreementType { get; set; } // Sale, Rent

        [Required]
        [Display(Name = "Buyer")]
        public string BuyerId { get; set; }

        [Required]
        [Display(Name = "Seller")]
        public string SellerId { get; set; }

        [Required]
        [Range(1, 100000000)]
        [Display(Name = "Amount (Birr)")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        [Required]
        [Display(Name = "Agreement Date")]
        [DataType(DataType.Date)]
        public DateTime AgreementDate { get; set; }

        [Required]
        [Display(Name = "Terms and Conditions")]
        public string Terms { get; set; }

        [Display(Name = "Agreement File")]
        public IFormFile AgreementFile { get; set; }

        public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Customers { get; set; }
    }

    public class RentHouseViewModel
    {
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }

        [Required]
        [Display(Name = "Monthly Rent")]
        public decimal MonthlyRent { get; set; }

        [Required]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        [Display(Name = "Installment Payment")]
        public bool IsInstallment { get; set; }

        [Display(Name = "Number of Installments")]
        [Range(1, 36)]
        public int InstallmentMonths { get; set; } = 1;

        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
    }

    public class BuyHouseViewModel
    {
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; }

        [Required]
        [Display(Name = "Property Price")]
        public decimal PropertyPrice { get; set; }

        [Required]
        [Display(Name = "Purchase Price")]
        public decimal PurchasePrice { get; set; }

        [Required]
        [Display(Name = "Purchase Date")]
        [DataType(DataType.Date)]
        public DateTime PurchaseDate { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; }

        [Required]
        [Display(Name = "Payment Terms")]
        public string PaymentTerms { get; set; }

        [Display(Name = "Installment Payment")]
        public bool IsInstallment { get; set; }

        [Display(Name = "Number of Installments")]
        [Range(1, 60)]
        public int InstallmentMonths { get; set; } = 1;

        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
    }
}