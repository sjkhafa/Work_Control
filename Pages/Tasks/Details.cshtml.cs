using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WorkControl.Data;
using WorkControl.Models;

namespace WorkControl.Pages.Tasks
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DetailsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Models.Task Task { get; set; }
        public bool CanEditAll { get; set; }
        public bool CanEditStatusOnly { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login");

            Task = await _context.Tasks
                .Include(t => t.Project)
                    .ThenInclude(p => p.Leader)
                .Include(t => t.Assignee)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (Task == null) return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);
            CanEditAll = Task.Project.LeaderId == user.Id || userRoles.Contains("Admin");
            CanEditStatusOnly = CanEditAll || Task.AssigneeId == user.Id;

            return Page();
        }
    }
}