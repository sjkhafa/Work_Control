using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WorkControl.Data;
using WorkControl.Models;

namespace WorkControl.Pages.Project
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public IndexModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Models.Project> Project { get; set; } = new();
        public List<ProjectType> ProjectTypes { get; set; } = new();
        public List<ProjectStatus> ProjectStatuses { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public InputModel Input { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? projectType, int? status)
        {
            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);

            IQueryable<Models.Project> query = _context.Project
                .AsNoTracking()
                .Include(p => p.Leader)
                .Include(p => p.ProjectType)
                .Include(p => p.Status);

            if (!userRoles.Contains("Admin") && !userRoles.Contains("Reader"))
            {
                query = query.Where(p => p.Tasks.Any(t => t.AssigneeId == user.Id));
            }
        
           

            if (!string.IsNullOrEmpty(Input.SearchString))
            {
                int id;
                bool isNumeric = int.TryParse(Input.SearchString, out id);

                if (isNumeric)
                {
                    query = query.Where(p => p.Id == id);
                }
                else
                {
                    query = query.Where(p => p.Name.Contains(Input.SearchString));
                }
            }

            if (projectType.HasValue)
            {
                query = query.Where(p => p.ProjectTypeId == projectType.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(p => p.StatusId == status.Value);
            }


            Project = await query.ToListAsync();
            ProjectTypes = await _context.ProjectTypes.ToListAsync();
            ProjectStatuses = await _context.ProjectStatuses.ToListAsync();

            return Page(); 
        }

        public class InputModel
        {
            public string SearchString { get; set; }
            public int? ProjectTypeId { get; set; }
            public int? StatusId { get; set; }
        }
    }
}