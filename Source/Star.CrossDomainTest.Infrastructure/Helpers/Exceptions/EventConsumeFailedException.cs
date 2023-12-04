using Star.CrossDomainTest.Infrastructure.Helpers.Event;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Exceptions;

public class EventConsumeFailedException : Exception
{
    public EventConsumeFailedException(PublishedEvent publishedEvent, string errorMessage, string containerName)
        : base(BuildMessage(publishedEvent.FullName, containerName, errorMessage))
    {
        PublishedEvent = publishedEvent;
        ErrorMessage = errorMessage;
    }

    public PublishedEvent PublishedEvent { get; }
    public string ErrorMessage { get; }

    private static string BuildMessage(string eventFullName, string containerName, string errorMessage)
    {
        return $"Unable to proces event of type {eventFullName} in container {containerName}: {errorMessage}";
    }
}