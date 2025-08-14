using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using WorkControl.Data;
using WorkControl.Models;
using Task = System.Threading.Tasks.Task;

namespace WorkControl.Pages.Tasks
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EditModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public bool CanEditAll { get; set; }
        public List<ApplicationUser> Users { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login");

            var task = await _context.Tasks
                .Include(t => t.Project)
                    .ThenInclude(p => p.Users)
                        .ThenInclude(u => u.User)
                .Include(t => t.Assignee)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();

            var userRoles = await _userManager.GetRolesAsync(user);
            CanEditAll = task.Project.LeaderId == user.Id || userRoles.Contains("Admin");

            //  Загружаем участников проекта
            Users = task.Project.Users.Select(u => u.User).ToList();

            Input = new InputModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                Deadline = task.Deadline,
                ProjectId = task.ProjectId,

                AssigneeId = task.AssigneeId,
                IsCompleted = task.IsCompleted
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var task = await _context.Tasks
                .Include(t => t.Project)
                .FirstOrDefaultAsync(t => t.Id == Input.Id);

            if (task == null) return NotFound();

            if (CanEditAll)
            {
                task.Title = Input.Title;
                task.Description = Input.Description;
                task.Deadline = Input.Deadline;
                task.AssigneeId = Input.AssigneeId;
            }

            task.IsCompleted = Input.IsCompleted;

            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Project/Details", new { id = task.ProjectId });
        }

        public class InputModel
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Заголовок обязателен")]
            public string Title { get; set; }

            public string Description { get; set; }

            public DateTime? Deadline { get; set; }

            public int ProjectId { get; set; }

            public string AssigneeId { get; set; }

            public bool IsCompleted { get; set; }
        }
    }
}