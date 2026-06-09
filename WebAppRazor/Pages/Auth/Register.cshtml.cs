using Application.Common;
using Application.CQRS;
using Application.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebAppRazor.PageModels
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly ICommandHandler<RegisterRequest, OperationResult<AuthUserDto>> _registerHandler;

        public RegisterModel(ICommandHandler<RegisterRequest, OperationResult<AuthUserDto>> registerHandler)
        {
            _registerHandler = registerHandler;
        }

        [BindProperty]
        public RegisterInputModel Input { get; set; } = new();

        public class RegisterInputModel : RegisterRequest
        {
            public RegisterInputModel()
            {
                Role = "Candidate";
                BirthDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-18));
            }
        }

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
            var result = await _registerHandler.HandleAsync(Input);
            if (!result.IsSuccess || result.Value is null)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "No fue posible crear la cuenta.");
                return Page();
            }

            return RedirectToPage("/Auth/VerifyEmail", new { email = result.Value.Email });
        }
    }
}
