using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WorkControl.Data;
using WorkControl.Models;
using System.ComponentModel.DataAnnotations;

namespace WorkControl.Pages.Tasks
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public List<ApplicationUser> Users { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int projectId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login");

            var project = await _context.Project
                .Include(p => p.Users)
                    .ThenInclude(u => u.User)
                .Include(p => p.Leader)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null) return NotFound();

            //  Проверяем: пользователь — лидер проекта или Админ?
            var userRoles = await _userManager.GetRolesAsync(user);
            bool isLeader = project.LeaderId == user.Id;
            bool isAdmin = userRoles.Contains("Admin");

            if (!isLeader && !isAdmin)
            {
                return RedirectToPage("/Account/AccessDenied");
            }

            //  Загружаем участников проекта
            Users = project.Users.Select(u => u.User).ToList();

            Input = new InputModel
            {
                ProjectId = projectId
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var task = new Models.Task
            {
                Title = Input.Title,
                Description = Input.Description,
                Deadline = Input.Deadline,
                ProjectId = Input.ProjectId,

                AssigneeId = Input.AssigneeId
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Project/Details", new { id = task.ProjectId });
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Заголовок обязателен")]
            public string Title { get; set; }

            public string Description { get; set; }

            public DateTime? Deadline { get; set; }

            [Required]
            public int ProjectId { get; set; }

            public string AssigneeId { get; set; }
        }
    }
}