using Ehealth.Models;
using System.ComponentModel.DataAnnotations;

namespace Ehealth.Viewmodels
{
    public class RegisterHospitalVM
    {
        public Hospital Hospital { get; set; } = new Hospital();
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "";
        [Required, DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }
}
