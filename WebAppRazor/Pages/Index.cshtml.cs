using Application.CQRS;
using Application.Features.Offers;
using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages
{
    [AllowAnonymous]
    public class IndexModel : PageModel
    {
        private readonly IQueryHandler<GetActiveOffersQuery, PagedOffersResult> _getOffersHandler;

        public IndexModel(IQueryHandler<GetActiveOffersQuery, PagedOffersResult> getOffersHandler)
        {
            _getOffersHandler = getOffersHandler;
        }

        public PagedOffersResult Result { get; private set; } = new([], 0, 1, 12);

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public WorkMode? WorkMode { get; set; }

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;

        public async Task OnGetAsync()
        {
            var isCandidate = User.IsInRole("Candidate");
            Result = await _getOffersHandler.HandleAsync(new GetActiveOffersQuery
            {
                CurrentUserId = isCandidate ? User.GetCurrentUserId() : null,
                IsCandidate = isCandidate,
                SearchTerm = SearchTerm,
                WorkMode = WorkMode,
                Page = CurrentPage,
                PageSize = 12
            });
        }
    }
}
