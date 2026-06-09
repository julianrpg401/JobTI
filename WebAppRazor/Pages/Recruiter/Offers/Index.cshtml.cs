using Application.CQRS;
using Application.Common;
using Application.Features.Recruiter;
using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages.Recruiter.Offers
{
    [Authorize(Roles = "Recruiter")]
    public class IndexModel : PageModel
    {
        private readonly IQueryHandler<GetRecruiterOffersQuery, IList<RecruiterOfferDto>> _getOffersHandler;
        private readonly ICommandHandler<DeleteOfferCommand, OperationResult> _deleteOfferHandler;
        private readonly IQueryHandler<GetRecruiterApplicationsQuery, RecruiterApplicationsPageDto> _getApplicationsHandler;

        public IndexModel(
            IQueryHandler<GetRecruiterOffersQuery, IList<RecruiterOfferDto>> getOffersHandler,
            ICommandHandler<DeleteOfferCommand, OperationResult> deleteOfferHandler,
            IQueryHandler<GetRecruiterApplicationsQuery, RecruiterApplicationsPageDto> getApplicationsHandler)
        {
            _getOffersHandler = getOffersHandler;
            _deleteOfferHandler = deleteOfferHandler;
            _getApplicationsHandler = getApplicationsHandler;
        }

        public IList<RecruiterOfferDto> Offers { get; private set; } = new List<RecruiterOfferDto>();

        [TempData]
        public string? FeedbackMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            Offers = await _getOffersHandler.HandleAsync(new GetRecruiterOffersQuery
            {
                RecruiterUserId = currentUserId.Value
            });
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(Guid offerPublicId)
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            var result = await _deleteOfferHandler.HandleAsync(new DeleteOfferCommand
            {
                RecruiterUserId = currentUserId.Value,
                OfferPublicId = offerPublicId
            });

            if (!result.IsSuccess)
            {
                FeedbackMessage = result.Error ?? "No fue posible eliminar la oferta.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetApplicationsJsonAsync(Guid offerPublicId)
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return new JsonResult(Array.Empty<object>());

            var result = await _getApplicationsHandler.HandleAsync(new GetRecruiterApplicationsQuery
            {
                RecruiterUserId = currentUserId.Value,
                OfferPublicId = offerPublicId
            });

            var items = result.Applications.Select(a => new
            {
                id = a.PublicId,
                candidateName = a.CandidateName,
                email = a.CanViewContact ? a.CandidateEmail : CensorEmail(a.CandidateEmail),
                phone = a.CanViewContact
                    ? (string.IsNullOrWhiteSpace(a.CandidatePhone) ? "No registrado" : a.CandidatePhone)
                    : "\u2022\u2022\u2022\u2022\u2022\u2022\u2022\u2022",
                canViewContact = a.CanViewContact,
                resumePublicId = a.ResumePublicId,
                resumeName = a.ResumeName,
                appliedAt = a.AppliedAt.ToString("dd/MM/yyyy"),
                statusLabel = ApplicationStatusHelper.GetLabel(a.Status)
            });

            return new JsonResult(items);
        }

        private static string CensorEmail(string email)
        {
            var at = email.IndexOf('@');
            if (at <= 0) return "\u2022\u2022\u2022@\u2022\u2022\u2022";
            return $"{email[0]}\u2022\u2022\u2022@\u2022\u2022\u2022";
        }
    }
}
