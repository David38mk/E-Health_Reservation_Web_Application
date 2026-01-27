using Ehealth.Models;
using System.ComponentModel.DataAnnotations;

namespace Ehealth.Viewmodels
{
    public class RegisterDoctorVM
    {
        public Doctor Doctor { get; set; } = new Doctor();
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "";
        [Required, DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }
}
