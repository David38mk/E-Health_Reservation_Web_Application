using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ehealth.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Ehealth.Areas.Identity.Data;

namespace Ehealth.Data
{
    public class EhealthContext : IdentityDbContext<EhealthUser>
    {
        public EhealthContext (DbContextOptions<EhealthContext> options)
            : base(options)
        {
        }

        public DbSet<Ehealth.Models.Hospital> Hospital { get; set; } = default!;
        public DbSet<Ehealth.Models.Specialty> Specialty { get; set; } = default!;
        public DbSet<Ehealth.Models.Doctor> Doctor { get; set; } = default!;
        public DbSet<Ehealth.Models.DoctorAvailability> DoctorAvailability { get; set; } = default!;
        public DbSet<Ehealth.Models.Patient> Patient { get; set; } = default!;
        public DbSet<Ehealth.Models.Appointment> Appointment { get; set; } = default!;
        public DbSet<Ehealth.Models.OnlineConsult> OnlineConsult { get; set; } = default!;


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // One appointment per availability slot (unique)
            builder.Entity<Appointment>()
                .HasIndex(a => a.DoctorAvailabilityId)
                .IsUnique();

            builder.Entity<Appointment>()
                .HasOne(a => a.DoctorAvailability)
                .WithOne(av => av.Appointment)
                .HasForeignKey<Appointment>(a => a.DoctorAvailabilityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany() // or .WithMany(p => p.Appointments) if you add navigation
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
