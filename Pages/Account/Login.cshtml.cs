using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkControl.Models;

namespace WorkControl.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<Models.ApplicationUser> _signInManager;
        private readonly UserManager<Models.ApplicationUser> _userManager;

        public LoginModel(
            SignInManager<Models.ApplicationUser> signInManager,
            UserManager<Models.ApplicationUser> userManager) 
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public class InputModel
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            if (!ModelState.IsValid)
                return Page();

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Пользователь не найден");
                return Page();
            }

            var passwordValid = await _userManager.CheckPasswordAsync(user, Input.Password);
            if (!passwordValid)
            {
                ModelState.AddModelError("", "Пароль неверный");
                return Page();
            }

            var result = await _signInManager.PasswordSignInAsync(user, Input.Password, false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return LocalRedirect(returnUrl ?? "/Project");
            }
            else if (result.RequiresTwoFactor)
            {
                ModelState.AddModelError("", "Требуется двухфакторная аутентификация");
                return Page();
            }
            else if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Пользователь заблокирован");
                return Page();
            }
            else if (result.IsNotAllowed)
            {
                ModelState.AddModelError("", "Вход невозможен. Возможно, email не подтверждён.");
                return Page();
            }
            else
            {
                ModelState.AddModelError("", "Неизвестная ошибка при входе");
                return Page();
            }
        }
    }
}