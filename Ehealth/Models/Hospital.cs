using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Ehealth.Models
{
    public class Hospital
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        [Required]
        [MaxLength(200)]
        public string Address { get; set; } = null!;
        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = null!;
        public string? Description { get; set; }
        public float Rating { get; set; }
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        [DisplayName("Photo")]
        public string? photoPath { get; set; }
        public string? IdentityUserId { get; set; }
    }
}
