using Application.Common;
using Application.CQRS;
using Application.Features.Recruiter;
using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages.Recruiter.Offers
{
    [Authorize(Roles = "Recruiter")]
    public class CreateModel : PageModel
    {
        private readonly ICommandHandler<CreateOfferCommand, OperationResult> _createOfferHandler;

        public CreateModel(ICommandHandler<CreateOfferCommand, OperationResult> createOfferHandler)
        {
            _createOfferHandler = createOfferHandler;
        }

        [BindProperty]
        public CreateOfferInputModel Input { get; set; } = new();

        public IEnumerable<SelectListItem> CurrencyOptions { get; private set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> WorkModeOptions { get; private set; } = Enumerable.Empty<SelectListItem>();
        public IEnumerable<SelectListItem> CountryOptions { get; private set; } = Enumerable.Empty<SelectListItem>();

        public class CreateOfferInputModel : CreateOfferCommand
        {
            public CreateOfferInputModel()
            {
                StartDate = DateOnly.FromDateTime(DateTime.Today);
                EndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(15));
            }
        }

        public IActionResult OnGet()
        {
            SetSelectOptions();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            SetSelectOptions();

            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Forbid();
            }

            Input.RecruiterUserId = currentUserId.Value;
            var result = await _createOfferHandler.HandleAsync(Input);
            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "No fue posible publicar la oferta.");
                return Page();
            }

            return RedirectToPage("/Recruiter/Offers/Index");
        }

        private void SetSelectOptions()
        {
            CurrencyOptions = Enum.GetValues<CurrencyCode>()
                .Select(value => new SelectListItem(value.ToString(), value.ToString()));

            WorkModeOptions = Enum.GetValues<WorkMode>()
                .Select(value => new SelectListItem(GetWorkModeLabel(value), value.ToString()));

            CountryOptions = Enum.GetValues<CountryCode>()
                .Select(value => new SelectListItem(value.ToString(), value.ToString()));
        }

        private static string GetWorkModeLabel(WorkMode mode) => mode switch
        {
            WorkMode.Remote => "Remota",
            WorkMode.OnSite => "Presencial",
            WorkMode.Hybrid => "Hibrida",
            _ => mode.ToString()
        };
    }
}
