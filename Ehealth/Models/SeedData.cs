using Ehealth.Areas.Identity.Data;
using Ehealth.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ehealth.Models
{
    public class SeedData
    {
        public static async Task CreateUserRoles(IServiceProvider serviceProvider)
        {
            var RoleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var UserManager = serviceProvider.GetRequiredService<UserManager<EhealthUser>>();
            IdentityResult roleResult;
            //Add Admin Role
            var roleCheck = await RoleManager.RoleExistsAsync("Admin");
            if (!roleCheck) { roleResult = await RoleManager.CreateAsync(new IdentityRole("Admin")); }
            roleCheck = await RoleManager.RoleExistsAsync("HospitalAdmin");
            if (!roleCheck) { roleResult = await RoleManager.CreateAsync(new IdentityRole("HospitalAdmin")); }
             roleCheck = await RoleManager.RoleExistsAsync("Doctor");
            if (!roleCheck) { roleResult = await RoleManager.CreateAsync(new IdentityRole("Doctor")); }
            roleCheck = await RoleManager.RoleExistsAsync("Patient");
            if (!roleCheck) { roleResult = await RoleManager.CreateAsync(new IdentityRole("Patient")); }

            EhealthUser user = await UserManager.FindByEmailAsync("admin@ehealth.com");
            if (user == null)
            {
                var User = new EhealthUser();
                User.Email = "admin@ehealth.com";
                User.UserName = "admin@ehealth.com";
                string userPWD = "Admin123";
                IdentityResult chkUser = await UserManager.CreateAsync(User, userPWD);
                //Add default User to Role Admin
                if (chkUser.Succeeded) { var result1 = await UserManager.AddToRoleAsync(User, "Admin"); }
            }
        }

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using (var context = new EhealthContext(
                serviceProvider.GetRequiredService<DbContextOptions<EhealthContext>>()))
            {
                await CreateUserRoles(serviceProvider);


                if (context.Doctor.Any() || context.Hospital.Any() || context.Specialty.Any())
                {
                    return;
                }

                // -----------------------------
                // Specialties
                // -----------------------------
                context.Specialty.AddRange(
                    new Specialty { Name = "Cardiology" },
                    new Specialty { Name = "Dermatology" },
                    new Specialty { Name = "Neurology" },
                    new Specialty { Name = "Orthopedics" },
                    new Specialty { Name = "Pediatrics" },
                    new Specialty { Name = "General Surgery" },
                    new Specialty { Name = "Internal Medicine" },
                    new Specialty { Name = "Ophthalmology" },
                    new Specialty { Name = "Psychiatry" },
                    new Specialty { Name = "Radiology" },
                    new Specialty { Name = "Urology" },
                    new Specialty { Name = "Endocrinology" },
                    new Specialty { Name = "Gastroenterology" },
                    new Specialty { Name = "Pulmonology" },
                    new Specialty { Name = "Rheumatology" }
                );

                context.SaveChanges();

                // -----------------------------
                // Hospitals
                // -----------------------------
                var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = serviceProvider.GetRequiredService<UserManager<EhealthUser>>();

                // Ensure HospitalAdmin role exists
                if (!await roleManager.RoleExistsAsync("HospitalAdmin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("HospitalAdmin"));
                }

                // Define hospital data
                var hospitalsSeed = new[]
                {
                    new { Name = "City General Hospital", Address = "123 Main Street", Phone = "+38970111111", Description = "Public city hospital", Rating = 4.3f },
                    new { Name = "St. Luke Medical Center", Address = "45 Health Avenue", Phone = "+38970222222", Description = "Private medical center", Rating = 4.6f },
                    new { Name = "Central Clinical Hospital", Address = "78 University Boulevard", Phone = "+38970333333", Description = "Teaching and research hospital", Rating = 4.2f },
                    new { Name = "NorthCare Hospital", Address = "12 Northern Road", Phone = "+38970444444", Description = "Regional healthcare provider", Rating = 4.0f },
                    new { Name = "MedPlus Specialty Hospital", Address = "9 Innovation Park", Phone = "+38970555555", Description = "Advanced specialty care hospital", Rating = 4.7f }
                };

                // Seed hospitals and HospitalAdmin users
                foreach (var h in hospitalsSeed)
                {
                    // Check if hospital exists
                    if (context.Hospital.Any(x => x.Name == h.Name)) continue;

                    // Create hospital
                    var hospital = new Hospital
                    {
                        Name = h.Name,
                        Address = h.Address,
                        PhoneNumber = h.Phone,
                        Description = h.Description,
                        Rating = h.Rating
                    };
                    context.Hospital.Add(hospital);
                    await context.SaveChangesAsync(); // save to generate Id for hospital

                    // Create hospital admin user
                    var email = h.Name.Replace(" ", "").Replace(".", "").Replace(",", "") + "@ehealth.com"; // sanitize for email
                    var user = await userManager.FindByEmailAsync(email);
                    if (user == null)
                    {
                        user = new EhealthUser
                        {
                            UserName = email,
                            Email = email,
                            EmailConfirmed = true
                        };
                        var result = await userManager.CreateAsync(user, "Hosp123!");
                        if (result.Succeeded)
                        {
                            await userManager.AddToRoleAsync(user, "HospitalAdmin");
                        }
                    }

              
                    hospital.IdentityUserId = user.Id;
                    context.Hospital.Update(hospital);
                    await context.SaveChangesAsync();
                }
                context.SaveChanges();


                // -----------------------------
                // Doctors
                // -----------------------------
                var doctorsSeed = new[]
                {
                    // City General Hospital (Id = 1)
                    new { Email = "m.anderson@ehealth.com", First = "Michael", Last = "Anderson", Phone = "+38970600001", Rating = 4.5f, HospitalId = 1, SpecialtyId = 1 },
                    new { Email = "s.johnson@ehealth.com", First = "Sarah", Last = "Johnson", Phone = "+38970600002", Rating = 4.3f, HospitalId = 1, SpecialtyId = 2 },
                    new { Email = "d.miller@ehealth.com", First = "David", Last = "Miller", Phone = "+38970600003", Rating = 4.6f, HospitalId = 1, SpecialtyId = 3 },
                    new { Email = "e.clark@ehealth.com", First = "Emily", Last = "Clark", Phone = "+38970600004", Rating = 4.4f, HospitalId = 1, SpecialtyId = 4 },
                    new { Email = "j.wilson@ehealth.com", First = "James", Last = "Wilson", Phone = "+38970600005", Rating = 4.2f, HospitalId = 1, SpecialtyId = 5 },

                    // St. Luke Medical Center (Id = 2)
                    new { Email = "a.peterson@ehealth.com", First = "Anna", Last = "Peterson", Phone = "+38970600006", Rating = 4.7f, HospitalId = 2, SpecialtyId = 6 },
                    new { Email = "r.brown@ehealth.com", First = "Robert", Last = "Brown", Phone = "+38970600007", Rating = 4.5f, HospitalId = 2, SpecialtyId = 7 },
                    new { Email = "l.davis@ehealth.com", First = "Laura", Last = "Davis", Phone = "+38970600008", Rating = 4.4f, HospitalId = 2, SpecialtyId = 8 },
                    new { Email = "t.moore@ehealth.com", First = "Thomas", Last = "Moore", Phone = "+38970600009", Rating = 4.6f, HospitalId = 2, SpecialtyId = 9 },
                    new { Email = "o.taylor@ehealth.com", First = "Olivia", Last = "Taylor", Phone = "+38970600010", Rating = 4.3f, HospitalId = 2, SpecialtyId = 10 },

                    // Central Clinical Hospital (Id = 3)
                    new { Email = "d.harris@ehealth.com", First = "Daniel", Last = "Harris", Phone = "+38970600011", Rating = 4.5f, HospitalId = 3, SpecialtyId = 11 },
                    new { Email = "s.martin@ehealth.com", First = "Sophia", Last = "Martin", Phone = "+38970600012", Rating = 4.4f, HospitalId = 3, SpecialtyId = 12 },
                    new { Email = "m.white@ehealth.com", First = "Matthew", Last = "White", Phone = "+38970600013", Rating = 4.6f, HospitalId = 3, SpecialtyId = 13 },
                    new { Email = "i.hall@ehealth.com", First = "Isabella", Last = "Hall", Phone = "+38970600014", Rating = 4.3f, HospitalId = 3, SpecialtyId = 14 },
                    new { Email = "a.young@ehealth.com", First = "Andrew", Last = "Young", Phone = "+38970600015", Rating = 4.5f, HospitalId = 3, SpecialtyId = 15 },

                    // NorthCare Hospital (Id = 4)
                    new { Email = "b.king@ehealth.com", First = "Benjamin", Last = "King", Phone = "+38970600016", Rating = 4.2f, HospitalId = 4, SpecialtyId = 1 },
                    new { Email = "n.scott@ehealth.com", First = "Natalie", Last = "Scott", Phone = "+38970600017", Rating = 4.1f, HospitalId = 4, SpecialtyId = 2 },
                    new { Email = "c.green@ehealth.com", First = "Christopher", Last = "Green", Phone = "+38970600018", Rating = 4.3f, HospitalId = 4, SpecialtyId = 3 },
                    new { Email = "g.baker@ehealth.com", First = "Grace", Last = "Baker", Phone = "+38970600019", Rating = 4.4f, HospitalId = 4, SpecialtyId = 4 },
                    new { Email = "j.adams@ehealth.com", First = "Joshua", Last = "Adams", Phone = "+38970600020", Rating = 4.0f, HospitalId = 4, SpecialtyId = 5 },

                    // MedPlus Specialty Hospital (Id = 5)
                    new { Email = "v.nelson@ehealth.com", First = "Victoria", Last = "Nelson", Phone = "+38970600021", Rating = 4.8f, HospitalId = 5, SpecialtyId = 6 },
                    new { Email = "j.carter@ehealth.com", First = "Jonathan", Last = "Carter", Phone = "+38970600022", Rating = 4.7f, HospitalId = 5, SpecialtyId = 7 },
                    new { Email = "h.mitchell@ehealth.com", First = "Hannah", Last = "Mitchell", Phone = "+38970600023", Rating = 4.6f, HospitalId = 5, SpecialtyId = 8 },
                    new { Email = "w.perez@ehealth.com", First = "William", Last = "Perez", Phone = "+38970600024", Rating = 4.5f, HospitalId = 5, SpecialtyId = 9 },
                    new { Email = "e.roberts@ehealth.com", First = "Ella", Last = "Roberts", Phone = "+38970600025", Rating = 4.4f, HospitalId = 5, SpecialtyId = 10 }
                };
                userManager = serviceProvider.GetRequiredService<UserManager<EhealthUser>>();

                foreach (var d in doctorsSeed)
                {
                    var user = await userManager.FindByEmailAsync(d.Email);
                    if (user != null)
                        continue;

                    user = new EhealthUser
                    {
                        UserName = d.Email,
                        Email = d.Email,
                        EmailConfirmed = true
                    };

                    var createResult = await userManager.CreateAsync(user, "Doctor123!");
                    if (!createResult.Succeeded)
                        continue;

                    await userManager.AddToRoleAsync(user, "Doctor");

                    context.Doctor.Add(new Doctor
                    {
                        IdentityUserId = user.Id,
                        FirstName = d.First,
                        LastName = d.Last,
                        PhoneNumber = d.Phone,
                        Rating = d.Rating,
                        HospitalId = d.HospitalId,
                        SpecialtyId = d.SpecialtyId
                    });
                }

                context.SaveChanges();

            }
        }
    }
}
