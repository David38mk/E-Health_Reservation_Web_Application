using Ehealth.Areas.Identity.Data;
using Ehealth.Data;
using Ehealth.Models;
using Ehealth.Viewmodels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ehealth.Controllers
{
    public class HospitalsController : Controller
    {
        private readonly EhealthContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly UserManager<EhealthUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public HospitalsController(EhealthContext context, UserManager<EhealthUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Hospitals
        public async Task<IActionResult> Index(string? NameSearch, float? MinRating)
        {
            IQueryable<Hospital> hospitals = _context.Hospital
                .AsNoTracking()
                .AsQueryable();


            if (!string.IsNullOrWhiteSpace(NameSearch))
            {
                
                hospitals = hospitals.Where(h => h.Name.Contains(NameSearch));
            }

            if (MinRating.HasValue)
            {
                hospitals = hospitals.Where(h => h.Rating >= MinRating.Value);
            }     

            var vm = new FilterHospitalsVM
            {
                NameSearch = NameSearch,
                MinRating = MinRating,
                Hospitals = await hospitals
                    .OrderByDescending(h => h.Rating)
                    .ThenBy(h => h.Name)
                    .ToListAsync()
            };

            return View(vm);
        }

        // GET: Hospitals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hospital = await _context.Hospital
                .Include(h => h.Doctors)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hospital == null)
            {
                return NotFound();
            }

            var viewmodel = new EditHospitalVM
            {
                Hospital = hospital,
                ExistingPhotoPath = hospital.photoPath
            };
            return View(viewmodel);
        }

        // GET: Hospitals/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new RegisterHospitalVM());
        }

        // POST: Hospitals/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(RegisterHospitalVM viewmodel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewmodel);
            }

            // Ensure Patient role exists
            if (!await _roleManager.RoleExistsAsync("HospitalAdmin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("HospitalAdmin"));
            }

            // Check email uniqueness
            var existingHA = await _userManager.FindByEmailAsync(viewmodel.Email);
            if (existingHA != null)
            {
                ModelState.AddModelError(nameof(viewmodel.Email), "A hospital with this email already exists!");
                return View(viewmodel);
            }

            // Create Identity user
            var user = new EhealthUser
            {
                UserName = viewmodel.Email,
                Email = viewmodel.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, viewmodel.Password);
            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, err.Description);
                }
                return View(viewmodel);
            }

            // Assign Patient role
            await _userManager.AddToRoleAsync(user, "HospitalAdmin");

            // Link Patient to Identity user
            viewmodel.Hospital.IdentityUserId = user.Id;

            // Save Patient
            _context.Hospital.Add(viewmodel.Hospital);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Hospitals/Edit/5
        [Authorize(Roles = "Admin, HospitalAdmin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hospital = await _context.Hospital.FindAsync(id);
            if (hospital == null)
            {
                return NotFound();
            }

            var viewmodel = new EditHospitalVM 
            { 
                Hospital = hospital, 
                ExistingPhotoPath = hospital.photoPath
            };
            return View(viewmodel);
        }

        // POST: Hospitals/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(EditHospitalVM viewmodel, [FromServices] IFileStorageService files)
        {
            if (!ModelState.IsValid)
                return View(viewmodel);

            var hospital = await _context.Hospital.FindAsync(viewmodel.Hospital.Id);
            if (hospital == null)
                return NotFound();

            // Update tracked entity fields
            hospital.Name = viewmodel.Hospital.Name;
            hospital.Address = viewmodel.Hospital.Address;
            hospital.PhoneNumber = viewmodel.Hospital.PhoneNumber;
            hospital.Description = viewmodel.Hospital.Description;
            hospital.Rating = viewmodel.Hospital.Rating;

            if (viewmodel.Photo != null && viewmodel.Photo.Length > 0)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(hospital.photoPath))
                        files.DeleteIfExists(hospital.photoPath, true);

                    hospital.photoPath = await files.SavePhotoAsync(viewmodel.Photo, "photos/hospitals");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(nameof(viewmodel.Photo), ex.Message);
                    viewmodel.ExistingPhotoPath = hospital.photoPath; // keep showing old image
                    return View(viewmodel);
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // GET: Hospitals/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hospital = await _context.Hospital
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hospital == null)
            {
                return NotFound();
            }

            return View(hospital);
        }

        // POST: Hospitals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hospital = await _context.Hospital.FindAsync(id);
            if (hospital != null)
            {
                _context.Hospital.Remove(hospital);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HospitalExists(int id)
        {
            return _context.Hospital.Any(e => e.Id == id);
        }

        // GET: Hospitals/MyDoctors/5
        public async Task<IActionResult> DoctorsByHospital(int? id)
        {
            if (id == null)
                return NotFound();

            var hospital = await _context.Hospital
                .Include(h => h.Doctors)
                    .ThenInclude(d => d.Specialty)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hospital == null)
                return NotFound();

            return View(hospital);
        }


        [Authorize(Roles = "HospitalAdmin")]
        public async Task<IActionResult> MyProfile()
        {
            var userId = _userManager.GetUserId(User);

            var hospital = await _context.Hospital
                .AsNoTracking().Include(t => t.Doctors)
                .FirstOrDefaultAsync(t => t.IdentityUserId == userId);

            if (hospital == null) return NotFound();

            var vm = new EditHospitalVM { 
                Hospital = hospital,
                ExistingPhotoPath = hospital.photoPath,
                IdentityUserId = userId
            };
            return View("Details", vm);
        }


        [Authorize(Roles = "HospitalAdmin")]
        public async Task<IActionResult> EditMyProfile()
        {
            var userId = _userManager.GetUserId(User);

            var hospital = await _context.Hospital
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.IdentityUserId == userId);

            if (hospital == null) return NotFound();

            var vm = new EditHospitalVM { Hospital = hospital, ExistingPhotoPath = hospital.photoPath, IdentityUserId = userId };

            return View("Edit", vm);
        }

        [Authorize(Roles = "HospitalAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMyProfile(EditHospitalVM vm, [FromServices] IFileStorageService files)
        {
            if (!ModelState.IsValid)
                return View("Edit", vm);

            var userId = _userManager.GetUserId(User);

            var hospital = await _context.Hospital
                .FirstOrDefaultAsync(t => t.Id == vm.Hospital.Id && t.IdentityUserId == userId);

            if (hospital == null) return Forbid();

            hospital.Name = vm.Hospital.Name;
            hospital.Address = vm.Hospital.Address;
            hospital.PhoneNumber = vm.Hospital.PhoneNumber;
            hospital.Description = vm.Hospital.Description;
            hospital.Rating = vm.Hospital.Rating;
   

            if (vm.Photo != null && vm.Photo.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(hospital.photoPath))
                    files.DeleteIfExists(hospital.photoPath, true);


                hospital.photoPath = await files.SavePhotoAsync(vm.Photo, "photos/hospitals");
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyProfile));
        }

        [Authorize(Roles = "HospitalAdmin")]
        public async Task<IActionResult> MyDoctors()
        {
            var userId = _userManager.GetUserId(User);

            var hospital = await _context.Hospital
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.IdentityUserId == userId);

            if (hospital == null)
                return NotFound("Hospital account is not linked to a hospital record.");

            var doctors = await _context.Doctor
                .Where(d => d.HospitalId == hospital.Id)
                .Include(d => d.Specialty)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.HospitalName = hospital.Name;
            return View(doctors);
        }

        [Authorize(Roles = "HospitalAdmin")]
        public IActionResult RegisterDoctor()
        {
            return RedirectToAction("Create", "Doctors");
        }
    }
}
