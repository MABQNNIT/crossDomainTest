namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public record ExtentedEventItem(string EventName, DateTime Timestamp, long DurationInMicro, string? SqlText, string DatabaseName);