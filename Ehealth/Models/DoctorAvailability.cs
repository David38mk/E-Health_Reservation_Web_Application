using System.ComponentModel.DataAnnotations;

namespace Ehealth.Models
{
    public class DoctorAvailability
    {
        public int Id { get; set; }

        [Required]
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public bool IsBooked { get; set; } = false;

        // link to appointment (optional but super useful)
        public Appointment? Appointment { get; set; }
    }
}
