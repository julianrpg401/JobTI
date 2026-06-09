using Application.Common;
using Application.CQRS;
using Application.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebAppRazor.Pages;

[AllowAnonymous]
public class VerifyEmailModel : PageModel
{
    private readonly ICommandHandler<VerifyEmailCodeCommand, OperationResult> _verifyEmailHandler;
    private readonly ICommandHandler<ResendVerificationCodeCommand, OperationResult> _resendCodeHandler;

    public VerifyEmailModel(
        ICommandHandler<VerifyEmailCodeCommand, OperationResult> verifyEmailHandler,
        ICommandHandler<ResendVerificationCodeCommand, OperationResult> resendCodeHandler)
    {
        _verifyEmailHandler = verifyEmailHandler;
        _resendCodeHandler = resendCodeHandler;
    }

    [BindProperty]
    public VerifyEmailInputModel Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? InfoMessage { get; set; }

    public class VerifyEmailInputModel
    {
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    public IActionResult OnGet(string? email = null)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            Input.Email = email;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostVerifyAsync()
    {
        var result = await _verifyEmailHandler.HandleAsync(new VerifyEmailCodeCommand
        {
            Email = Input.Email,
            Code = Input.Code
        });

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "No fue posible validar el codigo.");
            return Page();
        }

        SuccessMessage = "Correo verificado correctamente. Ya puedes iniciar sesion.";
        return RedirectToPage("/Auth/Login");
    }

    public async Task<IActionResult> OnPostResendAsync()
    {
        var result = await _resendCodeHandler.HandleAsync(new ResendVerificationCodeCommand
        {
            Email = Input.Email
        });

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "No fue posible reenviar el codigo.");
            return Page();
        }

        InfoMessage = "Si el correo existe y no esta verificado, enviamos un nuevo codigo.";
        return RedirectToPage("/Auth/VerifyEmail", new { email = Input.Email });
    }
}
