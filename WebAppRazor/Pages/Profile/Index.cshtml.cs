using Application.Common;
using Application.CQRS;
using Application.Features.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages.Profile
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IQueryHandler<GetUserProfileQuery, OperationResult<UserProfileDto>> _getUserProfileHandler;
        private readonly ICommandHandler<UpdateUserProfileCommand, OperationResult<AuthUserDto>> _updateUserProfileHandler;
        private readonly ICommandHandler<UploadProfilePhotoCommand, OperationResult<string>> _uploadPhotoHandler;
        private readonly IWebHostEnvironment _environment;

        public IndexModel(
            IQueryHandler<GetUserProfileQuery, OperationResult<UserProfileDto>> getUserProfileHandler,
            ICommandHandler<UpdateUserProfileCommand, OperationResult<AuthUserDto>> updateUserProfileHandler,
            ICommandHandler<UploadProfilePhotoCommand, OperationResult<string>> uploadPhotoHandler,
            IWebHostEnvironment environment)
        {
            _getUserProfileHandler = getUserProfileHandler;
            _updateUserProfileHandler = updateUserProfileHandler;
            _uploadPhotoHandler = uploadPhotoHandler;
            _environment = environment;
        }

        private string UploadsRoot => StoragePathResolver.GetUploadsRoot(HttpContext.RequestServices.GetRequiredService<IConfiguration>());

        public UserProfileDto? Profile { get; private set; }

        [BindProperty]
        public UpdateProfileInputModel Input { get; set; } = new();

        [BindProperty]
        public IFormFile? PhotoFile { get; set; }

        [TempData]
        public string? FeedbackMessage { get; set; }

        public bool IsCandidateProfile => string.Equals(Profile?.Role, "Candidate", StringComparison.OrdinalIgnoreCase);
        public bool IsRecruiterProfile => string.Equals(Profile?.Role, "Recruiter", StringComparison.OrdinalIgnoreCase);

        public class UpdateProfileInputModel : UpdateUserProfileCommand
        {
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            var loaded = await LoadProfileAsync(currentUserId.Value, syncInput: true);
            if (!loaded)
            {
                return Forbid();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            Input.CurrentUserId = currentUserId.Value;

            if (!ModelState.IsValid)
            {
                await LoadProfileAsync(currentUserId.Value, syncInput: false);
                return Page();
            }

            var result = await _updateUserProfileHandler.HandleAsync(Input);
            if (!result.IsSuccess || result.Value is null)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "No fue posible actualizar tu perfil.");
                await LoadProfileAsync(currentUserId.Value, syncInput: false);
                return Page();
            }

            await RefreshAuthClaimsAsync(result.Value);

            FeedbackMessage = "Perfil actualizado correctamente.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUploadPhotoAsync()
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            if (PhotoFile is null || PhotoFile.Length == 0)
            {
                FeedbackMessage = "Debes seleccionar una imagen.";
                return RedirectToPage();
            }

            var extension = Path.GetExtension(PhotoFile.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowedExtensions.Contains(extension))
            {
                FeedbackMessage = "Solo se permiten imágenes JPG, PNG o WebP.";
                return RedirectToPage();
            }

            if (PhotoFile.Length > 5 * 1024 * 1024)
            {
                FeedbackMessage = "La imagen no puede superar 5 MB.";
                return RedirectToPage();
            }

            var uploadsFolder = Path.Combine(UploadsRoot, "profile-photos");
            Directory.CreateDirectory(uploadsFolder);

            var storedFileName = $"{currentUserId.Value}_{Guid.NewGuid():N}{extension}";
            var physicalPath = Path.Combine(uploadsFolder, storedFileName);

            await using (var stream = System.IO.File.Create(physicalPath))
            {
                await PhotoFile.CopyToAsync(stream);
            }

            var relativePath = $"/uploads/profile-photos/{storedFileName}";

            var uploadResult = await _uploadPhotoHandler.HandleAsync(new UploadProfilePhotoCommand
            {
                CurrentUserId = currentUserId.Value,
                StoredPath = relativePath
            });

            if (!uploadResult.IsSuccess)
            {
                System.IO.File.Delete(physicalPath);
                FeedbackMessage = uploadResult.Error ?? "No fue posible guardar la foto.";
                return RedirectToPage();
            }

            FeedbackMessage = "Foto de perfil actualizada.";
            return RedirectToPage();
        }

        private async Task<bool> LoadProfileAsync(int currentUserId, bool syncInput)
        {
            var result = await _getUserProfileHandler.HandleAsync(new GetUserProfileQuery { CurrentUserId = currentUserId });
            if (!result.IsSuccess || result.Value is null)
            {
                return false;
            }

            Profile = result.Value;

            if (syncInput)
            {
                Input.FirstName = Profile.FirstName;
                Input.LastName = Profile.LastName;
                Input.BirthDate = Profile.BirthDate;
                Input.Phone = Profile.Phone;
                Input.Address = Profile.Address;
                Input.Bio = Profile.Bio;
            }

            return true;
        }

        private async Task RefreshAuthClaimsAsync(AuthUserDto user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authResult = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = authResult.Properties ?? new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);
        }
    }
}
