using Ehealth.Models;
using System.ComponentModel;

namespace Ehealth.Viewmodels
{
    public class EditDoctorVM
    {
        public Doctor Doctor { get; set; } = new Doctor();
        public string? ExistingPhotoPath { get; set; }
        [DisplayName("Hospital Photo")]
        public IFormFile? Photo { get; set; }

        public string? IdentityUserId { get; set; }
    }
}
