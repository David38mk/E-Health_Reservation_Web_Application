using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Ehealth.Viewmodels
{
    public class AnswerOnlineConsultVM
    {
        [Required]
        public int ConsultId { get; set; }

        [Required, MaxLength(4000)]
        public string Answer { get; set; } = "";

        public IFormFile? AnswerImage { get; set; } // optional
    }
}
