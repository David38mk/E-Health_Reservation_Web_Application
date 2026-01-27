using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Ehealth.Viewmodels
{
    public class CreateOnlineConsultVM
    {
        [Required]
        public int DoctorId { get; set; }

        [Required, MaxLength(2000)]
        public string Question { get; set; } = "";

        public IFormFile? Image { get; set; } // optional
    }
}
