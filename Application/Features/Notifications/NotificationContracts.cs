using Application.CQRS;
using Core.Enums;

namespace Application.Features.Notifications
{
    public class GetNotificationsQuery : IQuery<IList<NotificationDto>>
    {
        public int UserId { get; set; }
    }

    public class MarkReadCommand : ICommand
    {
        public int UserId { get; set; }
        public int NotificationId { get; set; }
    }

    public class MarkAllReadCommand : ICommand
    {
        public int UserId { get; set; }
    }

    public record NotificationDto(
        int Id,
        string Title,
        string Message,
        bool IsRead,
        DateTime Created,
        Guid? JobOfferPublicId,
        NotificationType Type = NotificationType.System);
}
