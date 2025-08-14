using Microsoft.AspNetCore.Identity;
using WorkControl.Models;

namespace WorkControl.Pages.Test
{
    public class CreateUserModel : Microsoft.AspNetCore.Mvc.RazorPages.PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public string Message { get; set; }

        public CreateUserModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async System.Threading.Tasks.Task OnGet()
        {
            var user = new ApplicationUser
            {
                UserName = "admin@example.com",
                Email = "admin@example.com"
            };

            var result = await _userManager.CreateAsync(user, "123456");

            if (result.Succeeded)
            {
                Message = "Пользователь создан";
            }
            else
            {
                Message = "Ошибка: " + string.Join(", ", result.Errors);
            }
        }
    }
}
