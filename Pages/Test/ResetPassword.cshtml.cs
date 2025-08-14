using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks; // <<< Добавь это
using WorkControl.Models;

namespace WorkControl.Pages.Test
{
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public string Message { get; set; }

        public ResetPasswordModel(UserManager<ApplicationUser> userManager)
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

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, "123456");

            if (result.Succeeded)
            {
                Message = "Пароль изменён на '123456'";
            }
            else
            {
                Message = "Ошибка при сбросе пароля.";
            }
        }
    }
}