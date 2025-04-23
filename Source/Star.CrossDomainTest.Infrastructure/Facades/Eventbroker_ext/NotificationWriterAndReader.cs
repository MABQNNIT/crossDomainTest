using Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext.Publisher;

namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker_ext;

internal class NotificationWriterAndReader : INotificationReader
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
