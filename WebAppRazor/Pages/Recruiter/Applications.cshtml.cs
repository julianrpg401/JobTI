using Application.Common;
using Application.CQRS;
using Application.Features.Recruiter;
using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages.Recruiter
{
    [Authorize(Roles = "Recruiter")]
    public class ApplicationsModel : PageModel
    {
        private readonly IQueryHandler<GetRecruiterApplicationsQuery, RecruiterApplicationsPageDto> _getApplicationsHandler;
        private readonly ICommandHandler<ChangeStatusCommand, OperationResult<Guid>> _changeStatusHandler;

        public ApplicationsModel(
            IQueryHandler<GetRecruiterApplicationsQuery, RecruiterApplicationsPageDto> getApplicationsHandler,
            ICommandHandler<ChangeStatusCommand, OperationResult<Guid>> changeStatusHandler)
        {
            _getApplicationsHandler = getApplicationsHandler;
            _changeStatusHandler = changeStatusHandler;
        }

        public IList<RecruiterOfferOptionDto> OfferOptions { get; private set; } = new List<RecruiterOfferOptionDto>();
        public IList<RecruiterApplicationDto> Applications { get; private set; } = new List<RecruiterApplicationDto>();
        public Guid? SelectedOfferPublicId { get; private set; }

        [TempData]
        public string? FeedbackMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(Guid? offerPublicId)
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Forbid();
            }

            SelectedOfferPublicId = offerPublicId;
            await LoadPageStateAsync(currentUserId.Value, offerPublicId);
            return Page();
        }

        public async Task<IActionResult> OnPostChangeStatusAsync(Guid applicationPublicId, ApplicationStatus nextStatus, Guid? offerPublicId)
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue)
            {
                return Forbid();
            }

            var result = await _changeStatusHandler.HandleAsync(new ChangeStatusCommand
            {
                RecruiterUserId = currentUserId.Value,
                ApplicationPublicId = applicationPublicId,
                NextStatus = nextStatus
            });
            if (!result.IsSuccess)
            {
                FeedbackMessage = result.Error;
                return RedirectToPage(new { offerPublicId });
            }

            FeedbackMessage = "Estado actualizado correctamente.";
            return RedirectToPage(new { offerPublicId = offerPublicId ?? result.Value });
        }

        public string GetStatusLabel(ApplicationStatus status) => ApplicationStatusHelper.GetLabel(status);

        private async Task LoadPageStateAsync(int recruiterUserId, Guid? offerPublicId)
        {
            var pageState = await _getApplicationsHandler.HandleAsync(new GetRecruiterApplicationsQuery
            {
                RecruiterUserId = recruiterUserId,
                OfferPublicId = offerPublicId
            });
            OfferOptions = pageState.OfferOptions;
            Applications = pageState.Applications;
        }
    }
}
