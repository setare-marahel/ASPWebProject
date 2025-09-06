using JobPortalWeb.Data;
using JobPortalWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobPortalWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly DBJobPortalweb _db;

        public HomeController(DBJobPortalweb db)
        {
            _db = db;
        }

       
        public async Task<IActionResult> Index(string? title, string? location)
        {
           
            var query = _db.Jobs
                           .Include(j => j.Employer)
                           .Where(j => j.IsActive && j.IsApproved);

           
            if (!string.IsNullOrWhiteSpace(title))
            {
                string t = title.Trim().ToLower();
                query = query.Where(j => j.Title.ToLower().Contains(t));
            }

           
            if (!string.IsNullOrWhiteSpace(location))
            {
                string loc = location.Trim().ToLower();
                query = query.Where(j => j.Location.ToLower().Contains(loc));
            }

            
            var jobs = await query
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();

            return View(jobs);
        }

       
        public async Task<IActionResult> JobDetails(int id)
        {
            var job = await _db.Jobs
                               .Include(j => j.Employer)
                               .FirstOrDefaultAsync(j => j.Id == id && j.IsActive && j.IsApproved);

            if (job == null)
                return NotFound();

            return View(job);
        }
    }
}
