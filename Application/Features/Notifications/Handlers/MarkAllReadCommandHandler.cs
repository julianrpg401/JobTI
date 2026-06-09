using Application.Abstractions.Persistence;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Notifications.Handlers
{
    public class MarkAllReadCommandHandler : ICommandHandler<MarkAllReadCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public MarkAllReadCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(MarkAllReadCommand command, CancellationToken cancellationToken = default)
        {
            var pending = await _unitOfWork.Notifications
                .Where(x => x.UserId == command.UserId && !x.IsRead)
                .ToListAsync(cancellationToken);

            foreach (var notification in pending)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
