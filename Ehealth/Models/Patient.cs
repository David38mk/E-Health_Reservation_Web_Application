using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Ehealth.Models
{
    public class Patient
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = null!;
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = null!;
        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = null!;
        public ICollection<Appointment>? Appointments { get; set; }
        public string? photoPath { get; set; }
        public string? IdentityUserId { get; set; }
    }
}
