using Application.Common;
using Application.CQRS;
using Application.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace WebAppRazor.Pages.Auth;

[AllowAnonymous]
[EnableRateLimiting("forgotPassword")]
public class ForgotPasswordModel : PageModel
{
    private readonly ICommandHandler<ForgotPasswordCommand, OperationResult> _handler;

    public ForgotPasswordModel(ICommandHandler<ForgotPasswordCommand, OperationResult> handler)
    {
        _handler = handler;
    }

    [BindProperty]
    public string Email { get; set; } = string.Empty;

    public bool Sent { get; private set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Index");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _handler.HandleAsync(new ForgotPasswordCommand
        {
            Email = Email,
            BaseUrl = $"{Request.Scheme}://{Request.Host}"
        });
        Sent = true;
        return Page();
    }
}
