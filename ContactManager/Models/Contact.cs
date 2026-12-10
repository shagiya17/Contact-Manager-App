using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ContactManager.Models
{
    public class Contact
    {
        public int ContactId { get; set; }

        [Required(ErrorMessage = "Please enter a first name.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Please enter a last name.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Please enter a phone number.")]
        [RegularExpression(@"^\(\d{3}\) \d{3}-\d{4}$", ErrorMessage = "Enter a phone number in the format (123) 456-7890.")]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "Please enter an email address.")]
        [RegularExpression(@"^[^\s@]+@[^\s@]+\.[^\s@]+$", ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }

        [ValidateNever]
        public Category? Category { get; set; }

        public DateTime DateAdded { get; set; }

        public string Slug => Regex.Replace($"{FirstName}-{LastName}".Trim(), "[^a-zA-Z0-9]+", "-")
            .Trim('-')
            .ToLowerInvariant();
    }
}
