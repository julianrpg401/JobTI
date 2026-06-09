using Application.Abstractions.Persistence;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Notifications.Handlers
{
    public class MarkReadCommandHandler : ICommandHandler<MarkReadCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public MarkReadCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(MarkReadCommand command, CancellationToken cancellationToken = default)
        {
            var notification = await _unitOfWork.Notifications
                .FirstOrDefaultAsync(x => x.Id == command.NotificationId && x.UserId == command.UserId, cancellationToken);

            if (notification is null) return;

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
