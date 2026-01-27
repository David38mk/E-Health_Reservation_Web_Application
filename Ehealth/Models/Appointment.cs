using System.ComponentModel.DataAnnotations;

namespace Ehealth.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public int DoctorAvailabilityId { get; set; }
        public DoctorAvailability DoctorAvailability { get; set; } = null!;

        [Required]
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Booked";
    }
}
