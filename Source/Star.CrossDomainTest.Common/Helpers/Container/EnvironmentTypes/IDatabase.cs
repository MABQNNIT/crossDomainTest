namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public interface IDatabase
{
    DatabaseContext Database { get; }
}