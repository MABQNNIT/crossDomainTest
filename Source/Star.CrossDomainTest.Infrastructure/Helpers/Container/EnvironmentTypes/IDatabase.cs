namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public interface IDatabase
{
    DatabaseContext? Database { get; }
}