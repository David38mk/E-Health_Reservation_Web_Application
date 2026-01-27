using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ehealth.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = null!;
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = null!;
        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = null!;
        public float Rating { get; set; }
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
        [Required]
        [DisplayName("Specialty")]
        public int SpecialtyId { get; set; }
        public Specialty? Specialty { get; set; }
        [Required]
        [DisplayName("Hospital")]
        public int HospitalId { get; set; }
        public Hospital? Hospital { get; set; }
        public ICollection<DoctorAvailability> Availabilities { get; set; } = new List<DoctorAvailability>();
        public string? photoPath { get; set; }
        public string? IdentityUserId { get; set; }
    }
}
