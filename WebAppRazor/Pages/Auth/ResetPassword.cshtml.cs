using Application.Common;
using Application.CQRS;
using Application.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebAppRazor.Pages.Auth;

[AllowAnonymous]
public class ResetPasswordModel : PageModel
{
    private readonly ICommandHandler<ResetPasswordCommand, OperationResult> _handler;

    public ResetPasswordModel(ICommandHandler<ResetPasswordCommand, OperationResult> handler)
    {
        _handler = handler;
    }

    [BindProperty]
    public ResetPasswordInputModel Input { get; set; } = new();

    public bool Success { get; private set; }

    public class ResetPasswordInputModel
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public IActionResult OnGet(string? email = null, string? token = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Index");
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
        {
            return RedirectToPage("/Auth/ForgotPassword");
        }

        Input.Email = email;
        Input.Token = token;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await _handler.HandleAsync(new ResetPasswordCommand
        {
            Email = Input.Email,
            Token = Input.Token,
            NewPassword = Input.NewPassword,
            ConfirmPassword = Input.ConfirmPassword
        });

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "No fue posible restablecer la contraseña.");
            return Page();
        }

        Success = true;
        return Page();
    }
}
