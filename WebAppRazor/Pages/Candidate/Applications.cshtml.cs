using Application.CQRS;
using Application.Common;
using Application.Features.Candidate;
using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages.Candidate
{
    [Authorize(Roles = "Candidate")]
    public class ApplicationsModel : PageModel
    {
        private readonly IQueryHandler<GetCandidateApplicationsQuery, IList<CandidateApplicationDto>> _getApplicationsHandler;

        public ApplicationsModel(IQueryHandler<GetCandidateApplicationsQuery, IList<CandidateApplicationDto>> getApplicationsHandler)
        {
            _getApplicationsHandler = getApplicationsHandler;
        }

        public IList<CandidateApplicationDto> Applications { get; private set; } = new List<CandidateApplicationDto>();

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            Applications = await _getApplicationsHandler.HandleAsync(new GetCandidateApplicationsQuery
            {
                CurrentUserId = currentUserId.Value
            });
            return Page();
        }

        public string GetStatusLabel(ApplicationStatus status) => ApplicationStatusHelper.GetLabel(status);
    }
}
