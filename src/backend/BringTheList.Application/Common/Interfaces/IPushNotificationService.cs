namespace BringTheList.Application.Common.Interfaces;

public interface IPushNotificationService
{
    Task SendAsync(Guid userId, string title, string body, CancellationToken cancellationToken = default);
}
