using System.ComponentModel.DataAnnotations;

namespace Ehealth.Viewmodels
{
    public class CreateWeeklyAvailabilityVM
    {
        [Required]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan Start { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan End { get; set; }

        [Range(1, 52)]
        public int WeeksAhead { get; set; } = 8;
    }
}
