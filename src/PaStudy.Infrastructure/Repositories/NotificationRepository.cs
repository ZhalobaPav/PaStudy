using System.Collections.Immutable;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PaStudy.Core.Entities.Notification;
using PaStudy.Core.Helpers.DTOs.Notification;
using PaStudy.Core.Helpers.StaticData;
using PaStudy.Core.Interfaces.Repository;
using PaStudy.Infrastructure.Data;
using PaStudy.Infrastructure.Extensions;

namespace PaStudy.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly PaStudyDbContext _context;

    public NotificationRepository(PaStudyDbContext context)
    {
        _context = context;
    }
    public async Task<ImmutableArray<NotificationDto>> GetNotificationsAsync(string userId, CancellationToken ct)
    {
        // Two short lists, because one condition with OR cannot use the index.
        var personal = Latest(n => n.RecipientUserId == userId);
        var general = Latest(n => n.RecipientUserId == null);

        return await personal.Concat(general)
            .OrderByDescending(n => n.Id)
            .Take(BaseConsts.TakeNotificationNumber)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                ClickActionUrl = n.ClickActionUrl,
                InvitationStatus = n.InvitationStatus,
                RecipientUserId = n.RecipientUserId,
                CourseId = n.CourseId,
                IsRead = n.IsRead
            }).ToImmutableArrayAsync(ct);
    }

    private IQueryable<Notification> Latest(Expression<Func<Notification, bool>> condition)
    {
        return _context.Set<Notification>()
            .AsNoTracking()
            .Where(condition)
            .OrderByDescending(n => n.Id)
            .Take(BaseConsts.TakeNotificationNumber);
    }

    public async Task MarkAsReadAsync(int notificationId, string userId, CancellationToken ct)
    {
        await _context.Set<Notification>()
            .Where(n => n.Id == notificationId && n.RecipientUserId == userId)
            .ExecuteUpdateAsync(update => update.SetProperty(n => n.IsRead, true), ct);
    }
    public async Task<Notification> AddNotificationAsync(CreateNotificationDto dto)
    {
        var notification = new Notification
        {
            Title = dto.Title,
            Message = dto.Message,
            Type = dto.Type,
            InvitationStatus = dto.Type == NotificationType.CourseInvitation ? InvitationStatus.Pending : null,
            ClickActionUrl = dto.ClickActionUrl,
            RecipientUserId = dto.RecipientUserId,
            CourseId = dto.CourseId,
            IsRead = dto.IsRead,
            Created = DateTime.UtcNow,
            CreatedBy = dto.RecipientUserId
        };
        await _context.Set<Notification>().AddAsync(notification);
        await _context.SaveChangesAsync();
        return notification;
    }

    // ARCH-DEVIATION AD-14: business checks belong in a Core service.
    public async Task<(bool Success, int? CourseId)> RespondToInvitationAsync(
        int notificationId,
        string userId,
        bool accept,
        CancellationToken ct)
    {
        var notification = await _context.Set<Notification>()
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.RecipientUserId == userId, ct);

        if (notification == null ||
            notification.Type != NotificationType.CourseInvitation ||
            notification.InvitationStatus != InvitationStatus.Pending)
        {
            return (false, null);
        }

        notification.InvitationStatus = accept ? InvitationStatus.Accepted : InvitationStatus.Declined;
        notification.IsRead = true;

        await _context.SaveChangesAsync(ct);

        return (true, notification.CourseId);
    }
}
