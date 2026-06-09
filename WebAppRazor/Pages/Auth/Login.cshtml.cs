using Application.Common;
using Application.CQRS;
using Application.Features.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace WebAppRazor.Pages
{
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    public class LoginModel : PageModel
    {
        private readonly IQueryHandler<LoginRequest, OperationResult<AuthUserDto>> _loginHandler;

        public LoginModel(IQueryHandler<LoginRequest, OperationResult<AuthUserDto>> loginHandler)
        {
            _loginHandler = loginHandler;
        }

        [BindProperty]
        public LoginInputModel Input { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        public class LoginInputModel : LoginRequest
        {
            public bool RememberMe { get; set; }
        }

        public IActionResult OnGet(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToPage("/Index");
            }

            if (!string.IsNullOrWhiteSpace(returnUrl))
            {
                ViewData["ReturnUrl"] = returnUrl;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            var result = await _loginHandler.HandleAsync(Input);
            if (!result.IsSuccess || result.Value is null)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Correo o contrasena invalidos.");
                return Page();
            }

            var user = result.Value;

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = Input.RememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(Input.RememberMe ? 14 : 1)
                });

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToPage("/Index");
        }
    }
}
