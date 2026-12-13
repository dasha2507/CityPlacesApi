using Application.Abstractions;
using Domain.StronglyTypedIds;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public sealed class LoggingEmailSendingService(ILogger<LoggingEmailSendingService> logger)
    : IEmailSendingService
{
    public Task SendPlaceCreatedNotificationAsync(
        PlaceId placeId,
        string title,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Notification sent: place '{Title}' ({PlaceId}) created.", title, placeId.Value);
        return Task.CompletedTask;
    }
}

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage(string? rootPath = null)
    {
        _rootPath = string.IsNullOrWhiteSpace(rootPath)
            ? Path.Combine(AppContext.BaseDirectory, "uploads")
            : Path.IsPathRooted(rootPath)
                ? rootPath
                : Path.Combine(AppContext.BaseDirectory, rootPath);
    }

    public async Task<string> SavePlaceImageAsync(
        PlaceId placeId,
        PlaceImageId attachmentId,
        string extension,
        Stream content,
        CancellationToken cancellationToken = default)
    {
        var normalizedExt = string.IsNullOrWhiteSpace(extension)
            ? string.Empty
            : (extension.StartsWith('.') ? extension : $".{extension}");

        var relativePath = $"{placeId.Value}/{attachmentId.Value}{normalizedExt}";
        var fullPath = Path.Combine(_rootPath, placeId.Value.ToString(), $"{attachmentId.Value}{normalizedExt}");
        var directory = Path.GetDirectoryName(fullPath)!;

        Directory.CreateDirectory(directory);
        await using var fileStream = File.Create(fullPath);
        if (content.CanSeek)
        {
            content.Position = 0;
        }
        await content.CopyToAsync(fileStream, cancellationToken);

        return relativePath;
    }
}