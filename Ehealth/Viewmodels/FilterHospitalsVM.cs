using Ehealth.Models;

namespace Ehealth.Viewmodels
{
    public class FilterHospitalsVM
    {
        public IList<Hospital> Hospitals { get; set; } = new List<Hospital>();
        public string? NameSearch { get; set; } 
        public float? MinRating { get; set; }
    }
}
