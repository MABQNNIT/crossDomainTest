namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public record ExtendedEventItem(string EventName, DateTime Timestamp, long DurationInMicro, string? SqlText, string DatabaseName);