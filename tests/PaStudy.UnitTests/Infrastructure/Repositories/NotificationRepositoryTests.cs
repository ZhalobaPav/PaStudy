using Microsoft.EntityFrameworkCore;
using PaStudy.Core.Entities.Notification;
using PaStudy.Infrastructure.Repositories;

namespace PaStudy.UnitTests.Infrastructure.Repositories;

public class NotificationRepositoryTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task GetNotifications_MixedRecipients_ReturnsOwnAndGeneralNewestFirst()
    {
        await AddAsync(Create("general", null), Create("own", "me"), Create("foreign", "other"));

        await using var context = _database.CreateContext();
        var result = await new NotificationRepository(context).GetNotificationsAsync("me", Ct);

        Assert.Equal(["own", "general"], result.Select(n => n.Title));
    }

    [Fact]
    public async Task MarkAsRead_ForeignNotification_LeavesItUnread()
    {
        await AddAsync(Create("own", "me"), Create("foreign", "other"));

        await using var context = _database.CreateContext();
        var repository = new NotificationRepository(context);
        foreach (var id in await context.Set<Notification>().Select(n => n.Id).ToListAsync(Ct))
            await repository.MarkAsReadAsync(id, "me", Ct);

        var read = await context.Set<Notification>().Where(n => n.IsRead).Select(n => n.Title).ToListAsync(Ct);
        Assert.Equal(["own"], read);
    }

    private static Notification Create(string title, string? recipient) =>
        new() { Title = title, Message = "", Type = NotificationType.GradeReceived, RecipientUserId = recipient };

    private async Task AddAsync(params Notification[] notifications)
    {
        await using var context = _database.CreateContext();
        foreach (var notification in notifications)
        {
            context.Add(notification);
            await context.SaveChangesAsync(Ct);
        }
    }
}
