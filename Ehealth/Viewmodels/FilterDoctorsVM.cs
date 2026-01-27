using Ehealth.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ehealth.Viewmodels
{
    public class FilterDoctorsVM
    {
        public IList<Doctor> Doctors { get; set; } = new List<Doctor>();
        public SelectList? Specialties { get; set; }
        public SelectList? Hospitals { get; set; }
        public string? NameSearch { get; set; } 
        public float? MinRating { get; set; }
        public int? SpecialtyId { get; set; }
        public int? HospitalId { get; set; }
    }
}
