using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WorkControl.Data;
using WorkControl.Models;

namespace WorkControl.Controllers
{
    [Authorize]
    public class ProjectController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProjectController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index(int? projectType, int? status)
        {
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            IQueryable<Project> projectQuery = _context.Project
                .Include(p => p.Leader)
                .Include(p => p.ProjectType)
                .Include(p => p.Status);
            if (!userRoles.Contains("Admin") && !userRoles.Contains("Reader"))
            {
                projectQuery = projectQuery.Where(p => p.Users.Any(u => u.UserId == user.Id));
            }

            if (projectType.HasValue)
            {
                projectQuery = projectQuery.Where(p => p.ProjectTypeId == projectType.Value);
            }

            if (status.HasValue)
            {
                projectQuery = projectQuery.Where(p => p.StatusId == status.Value);
            }
            ViewBag.ProjectTypes = await _context.ProjectTypes.ToListAsync();
            ViewBag.ProjectStatuses = await _context.ProjectStatuses.ToListAsync();

            return View(await projectQuery.ToListAsync());
        }
        public IActionResult Details(int id)
        {
            var project = _context.Project
                .Include(p => p.ProjectType)  
                    .ThenInclude(pt => pt.Name)  
                .Include(p => p.Status)
                    .ThenInclude(ps => ps.Name)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.Assignee)
                .Include(p => p.Users)
                    .ThenInclude(u => u.User)
                .FirstOrDefault(p => p.Id == id);
            if (project == null) return NotFound();
            var user = _userManager.GetUserAsync(User).Result;
            var userRoles = _userManager.GetRolesAsync(user).Result;
            bool isReader = userRoles.Contains("Admin") || userRoles.Contains("Reader");
            bool isLeader = project.LeaderId == user.Id;
            bool isAdmin = userRoles.Contains("Admin");
            if (!isReader && !isAdmin && !isLeader)
            {
                return RedirectToPage("/Account/AccessDenied");  // 
            }
            return View(project);
        }
    }
}