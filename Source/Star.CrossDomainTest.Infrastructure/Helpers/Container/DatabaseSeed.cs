namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public record DatabaseSeed(DatabaseContext Database, Func<string, ISecurityContext, Task> InsertData);
