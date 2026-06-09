using Application.CQRS;
using Application.Common;

namespace Application.Features.Auth
{
    public class LoginRequest : IQuery<OperationResult<AuthUserDto>>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterRequest : ICommand<OperationResult<AuthUserDto>>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string Role { get; set; } = "Candidate";
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }

    public class GetUserProfileQuery : IQuery<OperationResult<UserProfileDto>>
    {
        public int CurrentUserId { get; set; }
    }

    public class UpdateUserProfileCommand : ICommand<OperationResult<AuthUserDto>>
    {
        public int CurrentUserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Bio { get; set; }
    }

    public class UploadProfilePhotoCommand : ICommand<OperationResult<string>>
    {
        public int CurrentUserId { get; set; }
        public string StoredPath { get; set; } = string.Empty;
    }

    public class VerifyEmailCodeCommand : ICommand<OperationResult>
    {
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }

    public class ResendVerificationCodeCommand : ICommand<OperationResult>
    {
        public string Email { get; set; } = string.Empty;
    }

    public class ForgotPasswordCommand : ICommand<OperationResult>
    {
        public string Email { get; set; } = string.Empty;
        /// <summary>Base URL used to build the reset link (e.g. "https://jobti.com"). Set by the presentation layer.</summary>
        public string BaseUrl { get; set; } = string.Empty;
    }

    public class ResetPasswordCommand : ICommand<OperationResult>
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public record AuthUserDto(int UserId, string FullName, string Email, string Role);
    public record UserProfileDto(
        int UserId,
        string FullName,
        string FirstName,
        string LastName,
        string Email,
        string Role,
        DateOnly BirthDate,
        DateOnly RegisterDate,
        string? Phone,
        string? Address,
        string? ProfilePhotoPath,
        string? Bio,
        decimal? AverageRating,
        int RatingCount);
}
