using Ehealth.Models;
using System.ComponentModel.DataAnnotations;

namespace Ehealth.Viewmodels
{
    public class RegisterPatientVM
    {
        public Patient Patient { get; set; } = new Patient();
        // Identity fields
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "";
        [Required, DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }
}
