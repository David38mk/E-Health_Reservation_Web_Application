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
using System.Security.Claims;

namespace Ehealth.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly EhealthContext _context;
        private readonly UserManager<EhealthUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DoctorsController(EhealthContext context, UserManager<EhealthUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        private async Task<int?> GetMyHospitalIdAsync()
        {
            var userId = _userManager.GetUserId(User);

            return await _context.Hospital
                .Where(h => h.IdentityUserId == userId)
                .Select(h => (int?)h.Id)
                .FirstOrDefaultAsync();
        }


        // GET: Doctors
        public async Task<IActionResult> Index(int? hospitalId, int? specialtyId, string? nameSearch, float? minRating)
        {
            var q = _context.Doctor
        .Include(d => d.Hospital)
        .Include(d => d.Specialty)
        .AsNoTracking()
        .AsQueryable();

            if (hospitalId.HasValue && hospitalId.Value > 0)
                q = q.Where(d => d.HospitalId == hospitalId.Value);

            if (specialtyId.HasValue && specialtyId.Value > 0)
                q = q.Where(d => d.SpecialtyId == specialtyId.Value);

            if (!string.IsNullOrWhiteSpace(nameSearch))
            {
                var term = nameSearch.Trim();
                q = q.Where(d => d.FullName.Contains(term));
            }
                if (minRating.HasValue)
                    q = q.Where(d => d.Rating >= minRating.Value);

                var vm = new FilterDoctorsVM
                {
                    HospitalId = hospitalId,
                    SpecialtyId = specialtyId,
                    NameSearch = nameSearch,
                    MinRating = minRating,

                    Hospitals = new SelectList(
                        await _context.Hospital.AsNoTracking().OrderBy(h => h.Name).ToListAsync(),
                        "Id", "Name", hospitalId),

                    Specialties = new SelectList(
                        await _context.Specialty.AsNoTracking().OrderBy(s => s.Name).ToListAsync(),
                        "Id", "Name", specialtyId),

                    Doctors = await q
                        .OrderByDescending(d => d.Rating)
                        .ThenBy(d => d.LastName)
                        .ThenBy(d => d.FirstName)
                        .ToListAsync()
                };

                
            
            return View(vm);
        }


        // GET: Doctors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctor
                .Include(d => d.Hospital)
                .Include(d => d.Specialty)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doctor == null)
            {
                return NotFound();
            }

            if (User.IsInRole("HospitalAdmin"))
            {
                var myHospitalId = await GetMyHospitalIdAsync();
                if (myHospitalId == null) return Forbid();

                if (doctor.HospitalId != myHospitalId.Value)
                    return Forbid();
            }

            var viewmodel = new EditDoctorVM
            {
                Doctor = doctor,
                ExistingPhotoPath = doctor.photoPath
            };

            ViewData["HospitalId"] = new SelectList(_context.Hospital, "Id", "Name", doctor.HospitalId);
            ViewData["SpecialtyId"] = new SelectList(_context.Specialty, "Id", "Name", doctor.SpecialtyId);
            return View(viewmodel);
        }

        // GET: Doctors/Create
        [Authorize(Roles = "Admin,HospitalAdmin")]
        public async Task<IActionResult> Create()
        {
            ViewData["SpecialtyId"] = new SelectList(_context.Specialty, "Id", "Name");

            if (User.IsInRole("Admin"))
            {
                ViewData["HospitalId"] = new SelectList(_context.Hospital, "Id", "Name");
                return View(new RegisterDoctorVM());
            }

            // HospitalAdmin: prefill HospitalId
            var userId = _userManager.GetUserId(User);
            var hospital = await _context.Hospital.AsNoTracking()
                .FirstOrDefaultAsync(h => h.IdentityUserId == userId);

            if (hospital == null)
                return NotFound("Hospital account is not linked to a hospital record.");

            return View(new RegisterDoctorVM
            {
                Doctor = new Doctor
                {
                    HospitalId = hospital.Id
                }
            });
        }


        // POST: Doctors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,HospitalAdmin")]
        public async Task<IActionResult> Create(RegisterDoctorVM vm)
        {
            // 1) Force HospitalId for HospitalAdmin BEFORE validation
            if (User.IsInRole("HospitalAdmin"))
            {
                var userId = _userManager.GetUserId(User);

                var hospital = await _context.Hospital
                    .AsNoTracking()
                    .FirstOrDefaultAsync(h => h.IdentityUserId == userId);

                if (hospital == null)
                    return NotFound("Hospital account is not linked to a hospital record.");

                vm.Doctor.HospitalId = hospital.Id; // FORCE HERE
            }

            // 2) Manual checks for dropdowns (int defaults to 0)
            if (vm.Doctor.SpecialtyId == 0)
                ModelState.AddModelError("Doctor.SpecialtyId", "The Specialty field is required.");

            if (User.IsInRole("Admin") && vm.Doctor.HospitalId == 0)
                ModelState.AddModelError("Doctor.HospitalId", "The Hospital field is required.");

            // 3) If invalid, repopulate dropdowns and return view
            if (!ModelState.IsValid)
            {
                ViewData["SpecialtyId"] = new SelectList(_context.Specialty, "Id", "Name", vm.Doctor.SpecialtyId);

                if (User.IsInRole("Admin"))
                    ViewData["HospitalId"] = new SelectList(_context.Hospital, "Id", "Name", vm.Doctor.HospitalId);

                return View(vm);
            }

            // Ensure Doctor role exists
            if (!await _roleManager.RoleExistsAsync("Doctor"))
                await _roleManager.CreateAsync(new IdentityRole("Doctor"));

            // Email unique
            var existing = await _userManager.FindByEmailAsync(vm.Email);
            if (existing != null)
            {
                ModelState.AddModelError(nameof(vm.Email), "A doctor with this email already exists.");

                ViewData["SpecialtyId"] = new SelectList(_context.Specialty, "Id", "Name", vm.Doctor.SpecialtyId);
                if (User.IsInRole("Admin"))
                    ViewData["HospitalId"] = new SelectList(_context.Hospital, "Id", "Name", vm.Doctor.HospitalId);

                return View(vm);
            }

            // Create Identity user
            var doctorUser = new EhealthUser
            {
                UserName = vm.Email,
                Email = vm.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(doctorUser, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var err in result.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);

                ViewData["SpecialtyId"] = new SelectList(_context.Specialty, "Id", "Name", vm.Doctor.SpecialtyId);
                if (User.IsInRole("Admin"))
                    ViewData["HospitalId"] = new SelectList(_context.Hospital, "Id", "Name", vm.Doctor.HospitalId);

                return View(vm);
            }

            await _userManager.AddToRoleAsync(doctorUser, "Doctor");

            vm.Doctor.IdentityUserId = doctorUser.Id;

            _context.Doctor.Add(vm.Doctor);
            await _context.SaveChangesAsync();

            if (User.IsInRole("HospitalAdmin"))
                return RedirectToAction("MyDoctors", "Hospitals");

            return RedirectToAction(nameof(Index));
        }

        // GET: Doctors/Edit/5
        [Authorize(Roles = "Admin, HospitalAdmin, Doctor")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null) return NotFound();

            // Doctor can only edit self
            if (User.IsInRole("Doctor"))
            {
                var userId = _userManager.GetUserId(User);
                if (doctor.IdentityUserId != userId) return Forbid();
            }

            // HospitalAdmin can only edit doctors in their hospital
            if (User.IsInRole("HospitalAdmin"))
            {
                var myHospitalId = await GetMyHospitalIdAsync();
                if (myHospitalId == null) return Forbid();

                if (doctor.HospitalId != myHospitalId.Value) return Forbid();
            }

            var viewmodel = new EditDoctorVM
            {
                Doctor = doctor,
                ExistingPhotoPath = doctor.photoPath
            };

            ViewData["SpecialtyId"] = new SelectList(_context.Specialty, "Id", "Name", doctor.SpecialtyId);

            // Admin may change hospital. HospitalAdmin may NOT.
            if (User.IsInRole("Admin"))
                ViewData["HospitalId"] = new SelectList(_context.Hospital, "Id", "Name", doctor.HospitalId);

            return View(viewmodel);
        }


        // POST: Doctors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, HospitalAdmin, Doctor")]
        public async Task<IActionResult> Edit(EditDoctorVM viewmodel, [FromServices] IFileStorageService files)
        {
            if (!ModelState.IsValid)
            {
                ViewData["SpecialtyId"] = new SelectList(_context.Specialty, "Id", "Name", viewmodel.Doctor.SpecialtyId);
                if (User.IsInRole("Admin"))
                    ViewData["HospitalId"] = new SelectList(_context.Hospital, "Id", "Name", viewmodel.Doctor.HospitalId);

                return View(viewmodel);
            }

            var doctor = await _context.Doctor.FirstOrDefaultAsync(d => d.Id == viewmodel.Doctor.Id);
            if (doctor == null) return NotFound();

            // Doctor can only edit self
            if (User.IsInRole("Doctor"))
            {
                var userId = _userManager.GetUserId(User);
                if (doctor.IdentityUserId != userId) return Forbid();
            }

            // HospitalAdmin can only edit doctors in their hospital
            if (User.IsInRole("HospitalAdmin"))
            {
                var myHospitalId = await GetMyHospitalIdAsync();
                if (myHospitalId == null) return Forbid();

                if (doctor.HospitalId != myHospitalId.Value) return Forbid();

                // HARD RULE: hospital admin cannot reassign hospital even if someone posts it
                viewmodel.Doctor.HospitalId = doctor.HospitalId;
            }

            // Update allowed fields
            doctor.FirstName = viewmodel.Doctor.FirstName;
            doctor.LastName = viewmodel.Doctor.LastName;
            doctor.PhoneNumber = viewmodel.Doctor.PhoneNumber;
            doctor.Rating = viewmodel.Doctor.Rating;
            doctor.SpecialtyId = viewmodel.Doctor.SpecialtyId;

            // Only admin can change hospital
            if (User.IsInRole("Admin"))
                doctor.HospitalId = viewmodel.Doctor.HospitalId;

            if (viewmodel.Photo != null && viewmodel.Photo.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(doctor.photoPath))
                    files.DeleteIfExists(doctor.photoPath, true);

                doctor.photoPath = await files.SavePhotoAsync(viewmodel.Photo, "photos/doctors");
            }

            await _context.SaveChangesAsync();

            if (User.IsInRole("HospitalAdmin"))
                return RedirectToAction("MyDoctors", "Hospitals");

            if (User.IsInRole("Doctor"))
                return RedirectToAction(nameof(MyProfile));

            return RedirectToAction(nameof(Index));
        }



        // GET: Doctors/Delete/5
        [Authorize(Roles = "Admin, HospitalAdmin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctor
                .Include(d => d.Hospital)
                .Include(d => d.Specialty)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (doctor == null)
            {
                return NotFound();
            }
            if (User.IsInRole("HospitalAdmin"))
            {
                var myHospitalId = await GetMyHospitalIdAsync();
                if (myHospitalId == null) return Forbid();
                if (doctor.HospitalId != myHospitalId.Value) return Forbid();
            }

            return View(doctor);
        }

        // POST: Doctors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, HospitalAdmin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctor.FindAsync(id);
            if (User.IsInRole("HospitalAdmin"))
            {
                var myHospitalId = await GetMyHospitalIdAsync();
                if (myHospitalId == null) return Forbid();
                if (doctor.HospitalId != myHospitalId.Value) return Forbid();
            }
            if (doctor != null)
            {
                _context.Doctor.Remove(doctor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DoctorExists(int id)
        {
            return _context.Doctor.Any(e => e.Id == id);
        }

        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> MyProfile()
        {
            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctor
                .Include(d => d.Hospital)
                .Include(d => d.Specialty)
                .FirstOrDefaultAsync(t => t.IdentityUserId == userId);

            if (doctor == null) return NotFound();

            var vm = new EditDoctorVM
            {
                Doctor = doctor,
                ExistingPhotoPath = doctor.photoPath,
                IdentityUserId = userId
            };
            return View("Details", vm);
        }


        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> EditMyProfile()
        {
            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.IdentityUserId == userId);

            if (doctor == null) return NotFound();
            var vm = new EditDoctorVM { Doctor = doctor, ExistingPhotoPath = doctor.photoPath, IdentityUserId = userId };

            return View("Edit", vm);
        }

        [Authorize(Roles = "Doctor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMyProfile(EditDoctorVM vm, [FromServices] IFileStorageService files)
        {
            if (!ModelState.IsValid)
                return View("Edit", vm);

            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctor
                .FirstOrDefaultAsync(t => t.Id == vm.Doctor.Id && t.IdentityUserId == userId);

            if (doctor == null) return Forbid();

            doctor.FirstName = vm.Doctor.FirstName;
            doctor.LastName = vm.Doctor.LastName;
            doctor.PhoneNumber = vm.Doctor.PhoneNumber;
            doctor.Rating = vm.Doctor.Rating;
            doctor.SpecialtyId = vm.Doctor.SpecialtyId;


            if (vm.Photo != null && vm.Photo.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(doctor.photoPath))
                    files.DeleteIfExists(doctor.photoPath, true);


                doctor.photoPath = await files.SavePhotoAsync(vm.Photo, "photos/doctors");
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyProfile));
        }

        [Authorize(Roles = "Doctor")]
        public IActionResult CreateAvailability()
        {
            return View(new Ehealth.Viewmodels.CreateWeeklyAvailabilityVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> CreateAvailability(Ehealth.Viewmodels.CreateWeeklyAvailabilityVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            if (vm.End <= vm.Start)
            {
                ModelState.AddModelError("", "End time must be after start time.");
                return View(vm);
            }

            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdentityUserId == userId);

            if (doctor == null) return NotFound("Doctor account is not linked to a doctor record.");

            // Generate weekly slots
            var now = DateTime.Now;
            var today = now.Date;

            // find next occurrence of selected day
            int daysUntil = ((int)vm.DayOfWeek - (int)today.DayOfWeek + 7) % 7;
            var firstDate = today.AddDays(daysUntil);

            var slots = new List<DoctorAvailability>();

            for (int week = 0; week < vm.WeeksAhead; week++)
            {
                var date = firstDate.AddDays(7 * week);

                var start = date.Add(vm.Start);
                var end = date.Add(vm.End);

                // Optional: avoid duplicates / overlaps
                bool overlaps = await _context.DoctorAvailability.AnyAsync(a =>
                    a.DoctorId == doctor.Id &&
                    a.StartTime < end &&
                    start < a.EndTime);

                if (overlaps) continue;

                slots.Add(new DoctorAvailability
                {
                    DoctorId = doctor.Id,
                    StartTime = start,
                    EndTime = end,
                    IsBooked = false
                });
            }

            if (slots.Count == 0)
            {
                ModelState.AddModelError("", "No new slots created (they may overlap with existing ones).");
                return View(vm);
            }

            _context.DoctorAvailability.AddRange(slots);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyAvailabilities));
        }

        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> MyAvailabilities()
        {
            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdentityUserId == userId);

            if (doctor == null) return NotFound();

            var avail = await _context.DoctorAvailability
                .Where(a => a.DoctorId == doctor.Id)
                .OrderBy(a => a.StartTime)
                .AsNoTracking()
                .ToListAsync();

            return View(avail);
        }

        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> Availability(int id) // id = DoctorId
        {
            var doctor = await _context.Doctor
                .Include(d => d.Specialty)
                .Include(d => d.Hospital)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null) return NotFound();

            var slots = await _context.DoctorAvailability
                .Where(a => a.DoctorId == id && !a.IsBooked && a.StartTime >= DateTime.Now)
                .OrderBy(a => a.StartTime)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Doctor = doctor;
            return View(slots);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> BookAvailability(int availabilityId)
        {
            var userId = _userManager.GetUserId(User);

            var patient = await _context.Patient
                .FirstOrDefaultAsync(p => p.IdentityUserId == userId);

            if (patient == null)
                return NotFound("Patient account is not linked to a patient record.");

            // Load slot tracked
            var slot = await _context.DoctorAvailability
                .FirstOrDefaultAsync(a => a.Id == availabilityId);

            if (slot == null) return NotFound();

            if (slot.IsBooked)
                return BadRequest("This slot is already booked.");

            // Create appointment
            var appointment = new Appointment
            {
                DoctorAvailabilityId = slot.Id,
                PatientId = patient.Id,
                Status = "Booked"
            };

            // Mark slot booked
            slot.IsBooked = true;

            _context.Appointment.Add(appointment);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // If two users click at once, unique index may trigger -> treat as already booked
                return BadRequest("This slot was just booked by someone else. Please refresh.");
            }

            return RedirectToAction(nameof(Availability), new { id = slot.DoctorId });
        }

        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> MyPatients()
        {
            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdentityUserId == userId);

            if (doctor == null) return NotFound();

            var appts = await _context.Appointment
                .Include(a => a.Patient)
                .Include(a => a.DoctorAvailability)
                .Where(a => a.DoctorAvailability.DoctorId == doctor.Id)
                .OrderByDescending(a => a.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return View(appts);
        }

        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CreateConsult(int id) // id = DoctorId
        {
            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null) return NotFound();

            ViewBag.DoctorName = doctor.FullName;
            return View(new Ehealth.Viewmodels.CreateOnlineConsultVM { DoctorId = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> CreateConsult(
    Ehealth.Viewmodels.CreateOnlineConsultVM vm,
    [FromServices] IFileStorageService files)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var userId = _userManager.GetUserId(User);

            var patient = await _context.Patient
                .FirstOrDefaultAsync(p => p.IdentityUserId == userId);

            if (patient == null)
                return NotFound("Patient account is not linked to a patient record.");

            // confirm doctor exists
            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == vm.DoctorId);

            if (doctor == null) return NotFound("Doctor not found.");

            string? imgPath = null;

            if (vm.Image != null && vm.Image.Length > 0)
            {
                try
                {
                    imgPath = await files.SavePhotoAsync(vm.Image, "consults/questions");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(nameof(vm.Image), ex.Message);
                    return View(vm);
                }
            }

            var consult = new Ehealth.Models.OnlineConsult
            {
                DoctorId = vm.DoctorId,
                PatientId = patient.Id,
                Question = vm.Question,
                QuestionImagePath = imgPath,
                Status = "Pending"
            };

            _context.OnlineConsult.Add(consult);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyConsults));
        }

        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> MyConsults()
        {
            var userId = _userManager.GetUserId(User);

            var patient = await _context.Patient
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdentityUserId == userId);

            if (patient == null) return NotFound();

            var consults = await _context.OnlineConsult
                .Include(c => c.Doctor)
                .Where(c => c.PatientId == patient.Id)
                .OrderByDescending(c => c.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            return View(consults);
        }

        [Authorize] // allow authenticated users; we will restrict inside
        public async Task<IActionResult> ConsultDetails(int id)
        {
            var userId = _userManager.GetUserId(User);

            // Load consult with both sides (needed for ownership checks + view)
            var consult = await _context.OnlineConsult
                .Include(c => c.Doctor)
                .Include(c => c.Patient)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (consult == null)
                return NotFound();

            // Admin can view anything (optional)
            if (User.IsInRole("Admin"))
                return View(consult);

            // Patient can only view their own consult
            if (User.IsInRole("Patient"))
            {
                var patient = await _context.Patient
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.IdentityUserId == userId);

                if (patient == null) return NotFound();

                if (consult.PatientId != patient.Id)
                    return Forbid();

                return View(consult);
            }

            // Doctor can only view consults assigned to them
            if (User.IsInRole("Doctor"))
            {
                var doctor = await _context.Doctor
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.IdentityUserId == userId);

                if (doctor == null) return NotFound();

                if (consult.DoctorId != doctor.Id)
                    return Forbid();

                return View(consult);
            }

            return Forbid();
        }


        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> OnlineConsults()
        {
            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdentityUserId == userId);

            if (doctor == null) return NotFound();

            var consults = await _context.OnlineConsult
                .Include(c => c.Patient)
                .Where(c => c.DoctorId == doctor.Id)
                .OrderByDescending(c => c.CreatedAt)
                .AsNoTracking()
                .ToListAsync();

            var pending = consults.Where(c => c.Status == "Pending" && string.IsNullOrWhiteSpace(c.Answer)).ToList();
            var answered = consults.Where(c => c.Status == "Answered" || !string.IsNullOrWhiteSpace(c.Answer)).ToList();

            ViewBag.Pending = pending;
            ViewBag.Answered = answered;

            return View();
        }

        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> AnswerConsult(int id)
        {
            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdentityUserId == userId);

            if (doctor == null) return NotFound();

            var consult = await _context.OnlineConsult
                .Include(c => c.Patient)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctor.Id);

            if (consult == null) return Forbid();
            if (consult.Status == "Answered" || !string.IsNullOrWhiteSpace(consult.Answer))
            {
                return RedirectToAction(nameof(OnlineConsults));
            }



            ViewBag.Consult = consult;
            return View(new Ehealth.Viewmodels.AnswerOnlineConsultVM { ConsultId = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> AnswerConsult(
    Ehealth.Viewmodels.AnswerOnlineConsultVM vm,
    [FromServices] IFileStorageService files)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var userId = _userManager.GetUserId(User);

            var doctor = await _context.Doctor
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdentityUserId == userId);

            if (doctor == null) return NotFound();

            var consult = await _context.OnlineConsult
                .FirstOrDefaultAsync(c => c.Id == vm.ConsultId && c.DoctorId == doctor.Id);

            if (consult == null) return Forbid();
            if (consult.Status == "Answered" || !string.IsNullOrWhiteSpace(consult.Answer))
            {
                return Forbid(); // or return BadRequest("Already answered.");
            }


            string? answerImgPath = consult.AnswerImagePath;

            if (vm.AnswerImage != null && vm.AnswerImage.Length > 0)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(consult.AnswerImagePath))
                        files.DeleteIfExists(consult.AnswerImagePath, true);

                    answerImgPath = await files.SavePhotoAsync(vm.AnswerImage, "consults/answers");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(nameof(vm.AnswerImage), ex.Message);
                    return View(vm);
                }
            }

            consult.Answer = vm.Answer;
            consult.AnswerImagePath = answerImgPath;
            consult.AnsweredAt = DateTime.UtcNow;
            consult.Status = "Answered";

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(OnlineConsults));
        }

    }
}
