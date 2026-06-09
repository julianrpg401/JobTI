using Application.Common;
using Application.CQRS;
using Application.Features.Candidate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages.Candidate
{
    [Authorize(Roles = "Candidate")]
    public class ResumesModel : PageModel
    {
        private readonly IQueryHandler<GetResumesQuery, OperationResult<IList<ResumeListItemDto>>> _getResumesHandler;
        private readonly ICommandHandler<UploadResumeCommand, OperationResult> _uploadResumeHandler;
        private readonly ICommandHandler<SetPreferredResumeCommand, OperationResult> _setPreferredHandler;
        private readonly ICommandHandler<DeleteResumeCommand, OperationResult<string>> _deleteResumeHandler;
        private readonly IWebHostEnvironment _environment;

        public ResumesModel(
            IQueryHandler<GetResumesQuery, OperationResult<IList<ResumeListItemDto>>> getResumesHandler,
            ICommandHandler<UploadResumeCommand, OperationResult> uploadResumeHandler,
            ICommandHandler<SetPreferredResumeCommand, OperationResult> setPreferredHandler,
            ICommandHandler<DeleteResumeCommand, OperationResult<string>> deleteResumeHandler,
            IWebHostEnvironment environment)
        {
            _getResumesHandler = getResumesHandler;
            _uploadResumeHandler = uploadResumeHandler;
            _setPreferredHandler = setPreferredHandler;
            _deleteResumeHandler = deleteResumeHandler;
            _environment = environment;
        }

        private string UploadsRoot => Path.Combine(_environment.WebRootPath, "uploads");

        public IList<ResumeListItemDto> Resumes { get; private set; } = new List<ResumeListItemDto>();

        [BindProperty]
        public UploadResumeInputModel UploadInput { get; set; } = new();

        [TempData]
        public string? FeedbackMessage { get; set; }

        public class UploadResumeInputModel
        {
            [Required]
            [Display(Name = "Archivo PDF")]
            public IFormFile? ResumeFile { get; set; }

            [Display(Name = "Preferido")]
            public bool IsPreferred { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            var result = await _getResumesHandler.HandleAsync(new GetResumesQuery { CurrentUserId = currentUserId.Value });
            if (!result.IsSuccess || result.Value is null) return Forbid();

            Resumes = result.Value;
            return Page();
        }

        public async Task<IActionResult> OnPostUploadAsync()
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            if (!ModelState.IsValid)
            {
                await LoadResumesAsync(currentUserId.Value);
                return Page();
            }

            var file = UploadInput.ResumeFile;
            if (file is null || file.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Debes seleccionar un archivo PDF.");
                await LoadResumesAsync(currentUserId.Value);
                return Page();
            }

            const long MaxPdfSizeBytes = 2_621_440L; // 2.5 MB
            if (file.Length > MaxPdfSizeBytes)
            {
                ModelState.AddModelError(string.Empty, "El archivo PDF no puede superar 2.5 MB.");
                await LoadResumesAsync(currentUserId.Value);
                return Page();
            }

            var extension = Path.GetExtension(file.FileName);
            if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(file.ContentType, "application/pdf", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(string.Empty, "Solo se permiten archivos PDF.");
                await LoadResumesAsync(currentUserId.Value);
                return Page();
            }

            var candidateFolderName = currentUserId.Value.ToString();
            var uploadsFolder = Path.Combine(UploadsRoot, "resumes", candidateFolderName);
            Directory.CreateDirectory(uploadsFolder);

            var storedFileName = $"{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}.pdf";
            var physicalPath = Path.Combine(uploadsFolder, storedFileName);

            await using (var stream = System.IO.File.Create(physicalPath))
            {
                await file.CopyToAsync(stream);
            }

            var relativePath = $"/uploads/resumes/{candidateFolderName}/{storedFileName}";

            var result = await _uploadResumeHandler.HandleAsync(new UploadResumeCommand
            {
                CurrentUserId = currentUserId.Value,
                FileName = Path.GetFileName(file.FileName),
                StoredPath = relativePath,
                ContentType = "application/pdf",
                FileSizeBytes = file.Length,
                IsPreferred = UploadInput.IsPreferred
            });

            if (!result.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "No fue posible subir el CV.");
                await LoadResumesAsync(currentUserId.Value);
                return Page();
            }

            FeedbackMessage = "CV cargado correctamente.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSetPreferredAsync(Guid resumeId)
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            var result = await _setPreferredHandler.HandleAsync(new SetPreferredResumeCommand
            {
                CurrentUserId = currentUserId.Value,
                ResumePublicId = resumeId
            });

            if (!result.IsSuccess)
            {
                FeedbackMessage = result.Error;
                return RedirectToPage();
            }

            FeedbackMessage = "CV preferido actualizado.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(Guid resumeId)
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            var result = await _deleteResumeHandler.HandleAsync(new DeleteResumeCommand
            {
                CurrentUserId = currentUserId.Value,
                ResumePublicId = resumeId
            });

            if (!result.IsSuccess)
            {
                FeedbackMessage = result.Error;
                return RedirectToPage();
            }

            // Delete physical file
            if (!string.IsNullOrWhiteSpace(result.Value))
            {
                var physicalPath = Path.Combine(_environment.WebRootPath, result.Value.TrimStart('/'));
                if (System.IO.File.Exists(physicalPath))
                    System.IO.File.Delete(physicalPath);
            }

            FeedbackMessage = "CV eliminado correctamente.";
            return RedirectToPage();
        }

        private async Task LoadResumesAsync(int currentUserId)
        {
            var result = await _getResumesHandler.HandleAsync(new GetResumesQuery { CurrentUserId = currentUserId });
            Resumes = result.IsSuccess && result.Value is not null ? result.Value : new List<ResumeListItemDto>();
        }
    }
}
