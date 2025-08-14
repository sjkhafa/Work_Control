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
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DetailsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Models.Project Project { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool IsReader { get; set; }

        public List<UserWithTaskCount> UsersWithTaskCounts { get; set; } = new();
        public List<ApplicationUser> AvailableUsers { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login");

            var userRoles = await _userManager.GetRolesAsync(user);
            IsReader = userRoles.Contains("Admin") || userRoles.Contains("Reader");
            CanEdit = false;
            CanDelete = false;

            Project = await _context.Project
                .Include(p => p.ProjectType)
                .Include(p => p.Status)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.Assignee)
                .Include(p => p.Users)
                    .ThenInclude(u => u.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Project == null) return NotFound();

            CanEdit = Project.LeaderId == user.Id || userRoles.Contains("Admin");
            CanDelete = userRoles.Contains("Admin");

            IQueryable<Models.Task> tasksQuery = _context.Tasks
                .Where(t => t.ProjectId == id)
                .Include(t => t.Assignee);

            if (!IsReader && !CanEdit && !CanDelete)
            {
                tasksQuery = tasksQuery.Where(t => t.AssigneeId == user.Id);
            }

            Project.Tasks = await tasksQuery.ToListAsync();

            UsersWithTaskCounts = Project.Users
                .Select(pu => new UserWithTaskCount
                {
                    UserId = pu.User.Id,
                    UserName = pu.User.UserName,

                    TaskCount = Project.Tasks.Count(t => t.AssigneeId == pu.User.Id),
                    CompletedTaskCount = Project.Tasks.Count(t => t.AssigneeId == pu.User.Id && t.IsCompleted)
                })
                .ToList();

            var allUsers = await _userManager.Users.ToListAsync();
            AvailableUsers = allUsers
                .Where(u => !Project.Users.Any(pu => pu.UserId == u.Id))
                .ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAddUserAsync(string UserId, int id)
        {
            var project = await _context.Project
                .Include(p => p.Users)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            var currentUserRoles = await _userManager.GetRolesAsync(currentUser);

            if (project.LeaderId != currentUser.Id && !currentUserRoles.Contains("Admin"))
            {
                return Forbid();
            }

            if (!string.IsNullOrEmpty(UserId))
            {
                project.Users.Add(new ProjectUser
                {
                    ProjectId = id,
                    UserId = UserId
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/Project/Details", new { id });
        }

        public async Task<IActionResult> OnPostRemoveUserAsync(string userId, int id)
        {
            var project = await _context.Project
                .Include(p => p.Users)
                    .ThenInclude(u => u.User)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.Assignee)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            var currentUserRoles = await _userManager.GetRolesAsync(currentUser);

            if (project.LeaderId != currentUser.Id && !currentUserRoles.Contains("Admin"))
            {
                return Forbid();
            }

            var projectUser = project.Users.FirstOrDefault(u => u.UserId == userId);
            if (projectUser != null)
            {
                project.Users.Remove(projectUser);
            }

            foreach (var task in project.Tasks)
            {
                if (task.AssigneeId == userId)
                {
                    task.AssigneeId = null;
                    task.Assignee = null;
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("/Project/Details", new { id });
        }
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var project = await _context.Project
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.Assignee)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(currentUser);

            if (!userRoles.Contains("Admin"))
            {
                return Forbid();
            }

            foreach (var task in project.Tasks.ToList())
            {
                task.AssigneeId = null;
                task.Assignee = null;
            }

            _context.Project.Remove(project);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        public class UserWithTaskCount
        {
            public string UserId { get; set; }
            public string UserName { get; set; }
            public int TaskCount { get; set; }
            public int CompletedTaskCount { get; set; }
        }
    }
}