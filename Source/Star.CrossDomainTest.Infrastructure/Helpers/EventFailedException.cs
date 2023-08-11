namespace Star.CrossDomainTest.Infrastructure.Helpers;

public class EventFailedException : Exception
{
    public EventFailedException(StarApplication publisherApplication, string errorMessage) : base(BuildMessage(publisherApplication, errorMessage))
    {
    }

    private static string BuildMessage(StarApplication publisherApplication, string errorMessage)
    {
        return $"PublisherApplication: {publisherApplication}, errorMessage: {errorMessage}";
    }
}