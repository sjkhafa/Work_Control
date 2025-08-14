using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using WorkControl.Data;
using WorkControl.Models;
using Models = WorkControl.Models;

namespace WorkControl.Pages.Project
{
    [Authorize(Roles = "Admin")]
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
        public List<ProjectType> ProjectTypes { get; set; } = new();
        public List<ProjectStatus> ProjectStatuses { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            Users = await _userManager.Users.ToListAsync();
            ProjectTypes = await _context.ProjectTypes.ToListAsync();
            ProjectStatuses = await _context.ProjectStatuses.ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {

                Users = await _userManager.Users.ToListAsync();
                ProjectTypes = await _context.ProjectTypes.ToListAsync();
                ProjectStatuses = await _context.ProjectStatuses.ToListAsync();

                return Page();
            }

            var project = new Models.Project
            {
                Name = Input.Name,
                Description = Input.Description,
                LeaderId = Input.LeaderId,
                ProjectTypeId = Input.ProjectTypeId,
                StatusId = Input.StatusId,
                StartDate = DateTime.Now,
                EndDate = null
            };

            _context.Project.Add(project);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Project/Index");
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Нужно указать название проекта")]
            public string Name { get; set; }

            public string Description { get; set; }

            [Required(ErrorMessage = "Выберите лидера проекта")]
            public string LeaderId { get; set; }

            [Required(ErrorMessage = "Укажите тип проекта")]
            public int ProjectTypeId { get; set; }

            [Required(ErrorMessage = "Укажите статус проекта")]
            public int StatusId { get; set; }
        }
    }
}