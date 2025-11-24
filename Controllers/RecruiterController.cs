using Job_Recruitment_System.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Job_Recruitment_System.Controllers
{
    public class RecruiterController : Controller
    {
        private readonly ILogger<RecruiterController> _logger;
        private readonly JobDBContext _db;

        public RecruiterController(ILogger<RecruiterController> logger, JobDBContext db)
        {
            _logger = logger;
            _db = db;
        }

        // ============================
        // EDIT RECRUITER - GET
        // ============================
        public IActionResult EditRecruiter(int id)
        {
            try
            {
                var recruiter = _db.Recruiters.FirstOrDefault(r => r.Id == id);
                if (recruiter == null)
                {
                    TempData["Error"] = "Recruiter not found!";
                    return RedirectToAction("RecruiterView");
                }
                return View(recruiter);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                return RedirectToAction("RecruiterView");
            }
        }

        // ============================
        // EDIT RECRUITER - POST (FIXED VERSION)
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRecruiter(int Id, string CompanyName, string RecruiterName, string Sex, string Email, string Contact, IFormFile ProfileImage)
        {
            try
            {
                Console.WriteLine($"=== EDIT RECRUITER POST STARTED ===");
                Console.WriteLine($"ID: {Id}, Name: {RecruiterName}, Contact: {Contact}");

                // 🔥 VALIDATE CONTACT
                if (Contact?.Length != 11)
                {
                    ViewBag.Error = "Contact must be exactly 11 digits!";

                    // Return to view with current data
                    var recruiterData = _db.Recruiters.FirstOrDefault(r => r.Id == Id);
                    if (recruiterData != null)
                    {
                        recruiterData.CompanyName = CompanyName;
                        recruiterData.RecruiterName = RecruiterName;
                        recruiterData.Sex = Sex;
                        recruiterData.Email = Email;
                        recruiterData.Contact = Contact;
                    }
                    return View(recruiterData);
                }

                // 🔥 FIND EXISTING RECRUITER
                var existing = _db.Recruiters.FirstOrDefault(r => r.Id == Id);
                if (existing == null)
                {
                    TempData["Error"] = "Recruiter not found!";
                    return RedirectToAction("RecruiterView");
                }

                // 🔥 UPDATE FIELDS
                existing.CompanyName = CompanyName;
                existing.RecruiterName = RecruiterName;
                existing.Sex = Sex;
                existing.Email = Email;
                existing.Contact = Contact;

                // 🔥 OPTIONAL: UPDATE PROFILE IMAGE ONLY IF PROVIDED
                if (ProfileImage != null && ProfileImage.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/recruiters");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfileImage.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ProfileImage.CopyToAsync(stream);
                    }

                    existing.ProfileImage = fileName;
                    Console.WriteLine($"Profile image updated: {fileName}");
                }

                // 🔥 SAVE CHANGES
                _db.Recruiters.Update(existing);
                await _db.SaveChangesAsync();

                Console.WriteLine($"=== EDIT RECRUITER SUCCESS ===");
                TempData["Message"] = "Recruiter updated successfully!";
                return RedirectToAction("RecruiterView");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== EDIT RECRUITER ERROR: {ex.Message} ===");
                ViewBag.Error = $"Error updating recruiter: {ex.Message}";

                // Return to view with current data
                var recruiterData = _db.Recruiters.FirstOrDefault(r => r.Id == Id);
                if (recruiterData != null)
                {
                    recruiterData.CompanyName = CompanyName;
                    recruiterData.RecruiterName = RecruiterName;
                    recruiterData.Sex = Sex;
                    recruiterData.Email = Email;
                    recruiterData.Contact = Contact;
                }
                return View(recruiterData);
            }
        }

        // ============================
        // VIEW ALL RECRUITERS
        // ============================
        public IActionResult RecruiterView()
        {
            try
            {
                var recruiterList = _db.Recruiters.ToList();
                return View(recruiterList);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading recruiters: {ex.Message}";
                return View(new List<Recruiter>());
            }
        }

        // ============================
        // ADD RECRUITER - GET
        // ============================
        public IActionResult AddRecruiter()
        {
            return View();
        }

        // ============================
        // ADD RECRUITER - POST
        // ============================
        [HttpPost]
        public async Task<IActionResult> AddRecruiter(Recruiter recruiter)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // 🔹 Handle Profile Image Upload
                    var profileFile = Request.Form.Files["ProfileImage"];
                    if (profileFile != null && profileFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/recruiters");
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(profileFile.FileName);
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await profileFile.CopyToAsync(stream);
                        }

                        recruiter.ProfileImage = fileName;
                    }

                    // 🔹 Add recruiter to database
                    _db.Recruiters.Add(recruiter);
                    await _db.SaveChangesAsync();

                    TempData["Message"] = "Recruiter registered successfully!";
                    return RedirectToAction("Login", "Account");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error registering recruiter: {ex.Message}";
                    return View(recruiter);
                }
            }

            TempData["Error"] = "Please fill in all required fields correctly.";
            return View(recruiter);
        }


        // ============================
        // DELETE RECRUITER
        // ============================
        public IActionResult DeleteRecruiter(int id)
        {
            try
            {
                var recruiter = _db.Recruiters.FirstOrDefault(u => u.Id == id);
                if (recruiter == null)
                {
                    TempData["Error"] = "Recruiter not found!";
                    return RedirectToAction("RecruiterView");
                }

                _db.Recruiters.Remove(recruiter);
                _db.SaveChanges();

                TempData["Message"] = "Recruiter deleted successfully!";
                return RedirectToAction("RecruiterView");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting recruiter: {ex.Message}";
                return RedirectToAction("RecruiterView");
            }
        }

        // ============================
        // OTHER METHODS
        // ============================
        public IActionResult Login() => View();
        public IActionResult RegisterRecruiter() => View();

        public IActionResult RecruiterDashBoard()
        {
            var recruiterId = HttpContext.Session.GetInt32("RecruiterId");
            if (recruiterId == null) return RedirectToAction("Login", "Account");
            return View();
        }

        public IActionResult RecruiterProfile()
        {
            int? recruiterId = HttpContext.Session.GetInt32("RecruiterId");
            if (recruiterId == null) return RedirectToAction("Login", "Account");

            var recruiter = _db.Recruiters.FirstOrDefault(r => r.Id == recruiterId);
            if (recruiter == null) return NotFound("Recruiter not found.");

            return View(recruiter);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(Recruiter updatedRecruiter, IFormFile ProfileImage)
        {
            try
            {
                var recruiter = _db.Recruiters.FirstOrDefault(r => r.Id == updatedRecruiter.Id);
                if (recruiter != null)
                {
                    recruiter.RecruiterName = updatedRecruiter.RecruiterName;
                    recruiter.Sex = updatedRecruiter.Sex;
                    recruiter.Email = updatedRecruiter.Email;

                    if (updatedRecruiter.Contact?.Length != 11)
                    {
                        TempData["Error"] = "Contact must be exactly 11 digits!";
                        return RedirectToAction("RecruiterProfile");
                    }
                    recruiter.Contact = updatedRecruiter.Contact;

                    if (ProfileImage != null && ProfileImage.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/recruiters");
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);

                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfileImage.FileName);
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await ProfileImage.CopyToAsync(stream);
                        }

                        recruiter.ProfileImage = fileName;
                        HttpContext.Session.SetString("RecruiterProfile", fileName);
                    }

                    _db.Recruiters.Update(recruiter);
                    await _db.SaveChangesAsync();

                    HttpContext.Session.SetString("RecruiterName", recruiter.RecruiterName);
                    TempData["Message"] = "Profile updated successfully!";
                }
                else
                {
                    TempData["Error"] = "Recruiter not found!";
                }

                return RedirectToAction("RecruiterProfile");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating profile: {ex.Message}";
                return RedirectToAction("RecruiterProfile");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}