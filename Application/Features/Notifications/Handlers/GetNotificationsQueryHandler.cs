using Application.Abstractions.Persistence;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Notifications.Handlers
{
    public class GetNotificationsQueryHandler : IQueryHandler<GetNotificationsQuery, IList<NotificationDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetNotificationsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IList<NotificationDto>> HandleAsync(GetNotificationsQuery query, CancellationToken cancellationToken = default)
        {
            var notifications = await _unitOfWork.Notifications
                .Where(x => x.UserId == query.UserId)
                .OrderByDescending(x => x.Created)
                .Select(x => new
                {
                    x.Id,
                    x.Title,
                    x.Message,
                    x.IsRead,
                    x.Created,
                    x.JobApplicationId,
                    x.Type
                })
                .ToListAsync(cancellationToken);

            var applicationIds = notifications
                .Where(x => x.JobApplicationId.HasValue)
                .Select(x => x.JobApplicationId!.Value)
                .Distinct()
                .ToList();

            var offerByApplicationId = await _unitOfWork.JobApplications
                .Where(x => applicationIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.JobOfferId, cancellationToken);

            var offerIntIds = offerByApplicationId.Values.Distinct().ToList();
            var publicIdByOfferId = await _unitOfWork.JobOffers
                .Where(x => offerIntIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.PublicId, cancellationToken);

            return notifications.Select(x =>
            {
                Guid? jobOfferPublicId = null;
                if (x.JobApplicationId.HasValue && offerByApplicationId.TryGetValue(x.JobApplicationId.Value, out var offerId))
                {
                    if (publicIdByOfferId.TryGetValue(offerId, out var pubId))
                        jobOfferPublicId = pubId;
                }

                return new NotificationDto(x.Id, x.Title, x.Message, x.IsRead, x.Created, jobOfferPublicId, x.Type);
            }).ToList();
        }
    }
}
