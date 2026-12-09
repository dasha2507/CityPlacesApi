using Application.Abstractions;
using Domain.StronglyTypedIds;
using System.Collections.Concurrent;

namespace Tests.Common.TestDoubles;

public sealed class InMemoryEmailSendingService : IEmailSendingService
{
    public ConcurrentBag<PlaceCreatedNotification> Notifications { get; } = [];

    public Task SendPlaceCreatedNotificationAsync(
        PlaceId placeId,
        string title,
        CancellationToken cancellationToken = default)
    {
        Notifications.Add(new PlaceCreatedNotification(placeId.Value, title));
        return Task.CompletedTask;
    }
}

public sealed record PlaceCreatedNotification(Guid PlaceId, string Title);
