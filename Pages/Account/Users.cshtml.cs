using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using WorkControl.Models;
using Task = System.Threading.Tasks.Task;

namespace WorkControl.Pages.Account
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersModel(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public List<UserViewModel> UserList { get; set; } = new();
        public List<IdentityRole> Roles { get; set; } = new();

        public string SearchString { get; set; }

        public async Task OnGetAsync(string searchString)
        {
            SearchString = searchString;

            var users = await _userManager.Users.ToListAsync();
            Roles = await _roleManager.Roles.ToListAsync();

            IQueryable<ApplicationUser> filteredUsers = users.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                string lowerSearch = searchString.ToLower();

                filteredUsers = filteredUsers
                    .Where(u =>
                        u.UserName.ToLower().Contains(lowerSearch) ||
                        u.Email.ToLower().Contains(lowerSearch) ||
                        u.FullName.ToLower().Contains(lowerSearch) == true);
            }

            UserList = new List<UserViewModel>();

            foreach (var user in filteredUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);

                UserList.Add(new UserViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    FullName = user.FullName ?? "-",
                    PhoneNumber = user.PhoneNumber ?? "-",
                    Role = roles.FirstOrDefault() ?? "Нет роли"
                });
            }
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public async Task<IActionResult> OnPostEditUserAsync(InputModel input)
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync(SearchString); 
                return Page();
            }

            var user = await _userManager.FindByIdAsync(input.UserId);
            if (user == null)
            {
                ModelState.AddModelError("", "Пользователь не найден");
                await OnGetAsync(SearchString);
                return Page();
            }

            user.Email = input.Email;
            user.UserName = input.Email;
            user.FullName = input.FullName;
            user.PhoneNumber = input.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                await OnGetAsync(SearchString);
                return Page();
            }

            var oldRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, oldRoles);

            if (!string.IsNullOrEmpty(input.Role))
            {
                await _userManager.AddToRoleAsync(user, input.Role);
            }

            return RedirectToPage("/Account/Users");
        }

        public class UserViewModel
        {
            public string Id { get; set; }
            public string UserName { get; set; }
            public string Email { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }
            public string Role { get; set; }
        }

        public class InputModel
        {
            public string UserId { get; set; }

            [Required(ErrorMessage = "Email обязателен")]
            public string Email { get; set; }

            public string FullName { get; set; }

            public string PhoneNumber { get; set; }

            public string Role { get; set; }
        }
    }
}