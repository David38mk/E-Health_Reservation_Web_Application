using System.ComponentModel.DataAnnotations;

namespace Ehealth.Models
{
    public class OnlineConsult
    {
        public int Id { get; set; }

        [Required]
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        [Required]
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        [Required, MaxLength(2000)]
        public string Question { get; set; } = "";

        public string? QuestionImagePath { get; set; } // optional image

        [MaxLength(4000)]
        public string? Answer { get; set; } // filled by doctor

        public string? AnswerImagePath { get; set; } // optional (if you want doctor to attach too)

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? AnsweredAt { get; set; }

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Pending"; // Pending / Answered / Closed
    }
}
