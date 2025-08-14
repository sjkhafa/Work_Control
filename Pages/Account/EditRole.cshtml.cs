using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using WorkControl.Models;

namespace WorkControl.Pages.Account
{
    [Authorize(Roles = "Admin")]
    public class EditRoleModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public EditRoleModel(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _userManager.FindByEmailAsync(Input.UserName);
            if (user == null)
            {
                user = await _userManager.FindByNameAsync(Input.UserName);
                if (user == null)
                {
                    ModelState.AddModelError("", "Пользователь не найден");
                    return Page();
                }
            }

            var oldRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, oldRoles);

            var result = await _userManager.AddToRoleAsync(user, Input.Role);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return Page();
            }


            return RedirectToPage("/Project/Index");
        }

        public class InputModel
        {
            [Required(ErrorMessage = "Введите логин или email")]
            public string UserName { get; set; }

            [Required(ErrorMessage = "Выберите роль")]
            public string Role { get; set; }
        }
    }
}