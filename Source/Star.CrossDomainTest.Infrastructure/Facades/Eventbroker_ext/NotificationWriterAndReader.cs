using Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext.Publisher;
using Star.Foundation.EventBroker.Shared.Notification;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext;

internal class NotificationWriterAndReader : INotificationWriter, INotificationReader
{
    private readonly StringBuilder _stringBuilder = new StringBuilder();

    public Task Error(string message)
    {
        return Task.CompletedTask;
    }

    public Task Notify(string message)
    {
        _stringBuilder.AppendLine(message);
        return Task.CompletedTask;
    }

    public string GetAllText() => _stringBuilder.ToString();
}
