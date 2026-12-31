using System.Collections.Immutable;
using PaStudy.Core.Entities.Notification;
using PaStudy.Core.Helpers.DTOs.Notification;

namespace PaStudy.Core.Interfaces.Repository;

public interface INotificationRepository
{
    Task<Notification> AddNotificationAsync(CreateNotificationDto dto);
    Task<ImmutableArray<NotificationDto>> GetNotificationsAsync(string userId, CancellationToken ct);
    Task MarkAsReadAsync(int notificationId, string userId, CancellationToken ct);
    Task<(bool Success, int? CourseId)> RespondToInvitationAsync(
        int notificationId,
        string userId,
        bool accept,
        CancellationToken ct);
}
