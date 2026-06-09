using Application.Common;
using Application.CQRS;
using Application.Features.Offers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages.Offers
{
    [Authorize(Roles = "Candidate")]
    public class DetailsModel : PageModel
    {
        private readonly IQueryHandler<GetOfferDetailsQuery, OfferDetailsPageDto> _getDetailsHandler;
        private readonly ICommandHandler<ApplyToOfferCommand, OperationResult> _applyHandler;

        public DetailsModel(
            IQueryHandler<GetOfferDetailsQuery, OfferDetailsPageDto> getDetailsHandler,
            ICommandHandler<ApplyToOfferCommand, OperationResult> applyHandler)
        {
            _getDetailsHandler = getDetailsHandler;
            _applyHandler = applyHandler;
        }

        public OfferDetailsDto? Offer { get; private set; }
        public IList<CandidateResumeOptionDto> CandidateResumes { get; private set; } = new List<CandidateResumeOptionDto>();
        public bool AlreadyApplied { get; private set; }

        [TempData]
        public string? FeedbackMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Forbid();
            }

            await LoadPageStateAsync(id, currentUserId.Value);
            return Page();
        }

        public async Task<IActionResult> OnPostApplyAsync(Guid id, Guid resumeId)
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Forbid();
            }

            var result = await _applyHandler.HandleAsync(new ApplyToOfferCommand
            {
                OfferPublicId = id,
                CandidateUserId = currentUserId.Value,
                ResumePublicId = resumeId
            });
            if (!result.IsSuccess)
            {
                FeedbackMessage = result.Error;
                return RedirectToPage(new { id });
            }

            FeedbackMessage = "Postulacion enviada correctamente.";
            return RedirectToPage(new { id });
        }

        private async Task LoadPageStateAsync(Guid offerPublicId, int candidateUserId)
        {
            var pageState = await _getDetailsHandler.HandleAsync(new GetOfferDetailsQuery
            {
                OfferPublicId = offerPublicId,
                CandidateUserId = candidateUserId
            });
            Offer = pageState.Offer;
            AlreadyApplied = pageState.AlreadyApplied;
            CandidateResumes = pageState.CandidateResumes;
        }
    }
}
