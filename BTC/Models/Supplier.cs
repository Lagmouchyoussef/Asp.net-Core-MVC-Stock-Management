using System.ComponentModel.DataAnnotations;

namespace BTC.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The company name is required")]
        [MaxLength(150)]
        [Display(Name = "Company name")]
        public string CompanyName { get; set; } = string.Empty;

        [Required(ErrorMessage = "The city is required")]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Invalid email")]
        [MaxLength(150)]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [MaxLength(30)]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Phone")]
        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Creation date")]
        public DateTime CreationDate { get; set; } = DateTime.Today;

        [Range(0, 5, ErrorMessage = "The rating must be between 0 and 5")]
        public int Rating { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }
}
