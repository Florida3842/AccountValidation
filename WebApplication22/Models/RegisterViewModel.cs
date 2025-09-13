using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace WebApplication22.Models
{
    public class RegisterViewModel
    {
        [ValidateNever]
        public bool TermsOfService { get; set; }

        [CreditCard]
        public string CreditCardNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string Password { get; set; }

        [Required]
        [StringLength(100)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        [Range(18, 100)]
        public int Age { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(@"^\w+$", ErrorMessage = "Допустимы только буквы, цифры и подчёркивания")]
        [Remote("CheckUsername", "AccountController")]
        public string Username { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Url]
        public string Website { get; set; }
    }
}
