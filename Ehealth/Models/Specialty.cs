using System.ComponentModel.DataAnnotations;

namespace Ehealth.Models
{
    public class Specialty
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
