using Application.CQRS;
using Application.Features.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebAppRazor.Extensions;

namespace WebAppRazor.Pages.Notifications
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly IQueryHandler<GetNotificationsQuery, IList<NotificationDto>> _getNotificationsHandler;
        private readonly ICommandHandler<MarkReadCommand> _markReadHandler;
        private readonly ICommandHandler<MarkAllReadCommand> _markAllReadHandler;

        public IndexModel(
            IQueryHandler<GetNotificationsQuery, IList<NotificationDto>> getNotificationsHandler,
            ICommandHandler<MarkReadCommand> markReadHandler,
            ICommandHandler<MarkAllReadCommand> markAllReadHandler)
        {
            _getNotificationsHandler = getNotificationsHandler;
            _markReadHandler = markReadHandler;
            _markAllReadHandler = markAllReadHandler;
        }

        public IList<NotificationDto> Notifications { get; private set; } = new List<NotificationDto>();

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            Notifications = await _getNotificationsHandler.HandleAsync(new GetNotificationsQuery { UserId = currentUserId.Value });
            return Page();
        }

        public async Task<IActionResult> OnPostMarkReadAsync(int notificationId)
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            await _markReadHandler.HandleAsync(new MarkReadCommand { UserId = currentUserId.Value, NotificationId = notificationId });
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostMarkAllReadAsync()
        {
            var currentUserId = User.GetCurrentUserId();
            if (!currentUserId.HasValue) return Forbid();

            await _markAllReadHandler.HandleAsync(new MarkAllReadCommand { UserId = currentUserId.Value });
            return RedirectToPage();
        }
    }
}
