using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkControl.Models;

namespace WorkControl.Pages.Test
{
    public class UserTestModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public string Message { get; set; }

        public UserTestModel(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async System.Threading.Tasks.Task OnGet(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                Message = "Пользователь не найден";
                return;
            }

            var checkPassword = await _userManager.CheckPasswordAsync(user, "123456");
            Message = checkPassword ? "✅ Пароль верный!" : "❌ Пароль НЕ совпадает!";
        }
    }
}