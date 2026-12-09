using System.ComponentModel.DataAnnotations;

namespace UGTS.Models
{
    public class ObjectionNoficationModel
    {
        [Required(ErrorMessage = "ObjectionId is required.")]
        [RegularExpression(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$", ErrorMessage = "Invalid ObjectionId format.")]
        public string objectionId { get; set; } = string.Empty;

        [Required(ErrorMessage = "ugtsno is required.")]
        [RegularExpression(@"^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$", ErrorMessage = "Invalid UgtsReferenceNo format.")]
        public string? ugtsReferenceNo { get; set; }

        [Required(ErrorMessage = "TransactionReferenceNo is required.")]
        public string transactionReferenceNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "CustomerName is required.")]
        public string customerName { get; set; } = string.Empty;

        //[Required(ErrorMessage = "Email is required.")]
        //[EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? email { get; set; }

        //[Required(ErrorMessage = "TelephoneNumber is required.")]
        public string? telephoneNumber { get; set; }

        [Required(ErrorMessage = "Plate is required.")]
        [MinLength(3, ErrorMessage = "Plate cannot be less than 3 characters.")]
        public string plate { get; set; } = string.Empty;

        [Required(ErrorMessage = "ObjectionStatus is required.")]
        public string objectionStatus { get; set; }

        [Required(ErrorMessage = "ObjectionDate is required.")]
        public string objectionDate { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string description { get; set; }
    }
}