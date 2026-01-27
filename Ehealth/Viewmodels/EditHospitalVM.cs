using Ehealth.Models;


using System.ComponentModel;

namespace Ehealth.Viewmodels
{
    public class EditHospitalVM
    {
        public Hospital Hospital { get; set; } = new Hospital();
        public string? ExistingPhotoPath { get; set; }
        [DisplayName("Hospital Photo")]
        public IFormFile? Photo { get; set; }

        public string? IdentityUserId { get; set; }
    }
}
