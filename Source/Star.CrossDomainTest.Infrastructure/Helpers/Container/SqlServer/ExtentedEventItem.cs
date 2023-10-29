namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public record ExtentedEventItem(string EventName, DateTime Timestamp, long DurationInMs, string? SqlText, string DatabaseName);