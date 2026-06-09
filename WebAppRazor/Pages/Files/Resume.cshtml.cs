using Application.CQRS;
using Application.Features.Candidate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages.Files;

[Authorize]
public class ResumeModel : PageModel
{
    private readonly IQueryHandler<GetResumeFileQuery, ResumeFileDto?> _handler;
    private readonly IWebHostEnvironment _environment;

    public ResumeModel(
        IQueryHandler<GetResumeFileQuery, ResumeFileDto?> handler,
        IWebHostEnvironment environment)
    {
        _handler = handler;
        _environment = environment;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var currentUserId = User.GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Forbid();
        }

        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var result = await _handler.HandleAsync(new GetResumeFileQuery
        {
            ResumePublicId = id,
            RequestingUserId = currentUserId.Value,
            RequestingUserRole = role
        });

        if (result is null)
        {
            return NotFound();
        }

        // Stored path is relative like "/uploads/resumes/{userId}/{file}.pdf"
        // Convert to physical path inside wwwroot
        var relativePath = result.PhysicalPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var physicalPath = Path.Combine(_environment.WebRootPath, relativePath);

        if (!System.IO.File.Exists(physicalPath))
        {
            return NotFound();
        }

        return PhysicalFile(physicalPath, result.ContentType, result.FileName);
    }
}
