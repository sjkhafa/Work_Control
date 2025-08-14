using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using WorkControl.Data;
using WorkControl.Models;

namespace WorkControl.Pages.Project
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

        public List<ApplicationUser> Users { get; set; } = new();
        public List<ProjectType> ProjectTypes { get; set; } = new();
        public List<ProjectStatus> ProjectStatuses { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var project = await _context.Project
                .Include(p => p.Leader)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null) return NotFound(); 

            Users = await _userManager.Users.ToListAsync();
            ProjectTypes = await _context.ProjectTypes.ToListAsync();
            ProjectStatuses = await _context.ProjectStatuses.ToListAsync();

            Input = new InputModel
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                LeaderId = project.LeaderId,
                ProjectTypeId = project.ProjectTypeId,
                StatusId = project.StatusId,
                EndDate = project.EndDate
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var project = await _context.Project.FindAsync(Input.Id);
            if (project == null) return NotFound();

            project.Name = Input.Name;
            project.Description = Input.Description;
            project.LeaderId = Input.LeaderId;
            project.ProjectTypeId = Input.ProjectTypeId;
            project.StatusId = Input.StatusId;
            project.EndDate = Input.EndDate; 

            _context.Project.Update(project);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Details", new { id = project.Id });
        }

        public class InputModel
        {
            [Required]
            public int Id { get; set; }

            [Required(ErrorMessage = "Нужно указать название проекта")]
            public string Name { get; set; }

            public string Description { get; set; }

            [Required(ErrorMessage = "Выберите лидера проекта")]
            public string LeaderId { get; set; }

            [Required(ErrorMessage = "Укажите тип проекта")]
            public int ProjectTypeId { get; set; }

            [Required(ErrorMessage = "Укажите статус проекта")]
            public int StatusId { get; set; }

            [Display(Name = "Дата завершения проекта")]
            public DateTime? EndDate { get; set; }
        }
    }
}