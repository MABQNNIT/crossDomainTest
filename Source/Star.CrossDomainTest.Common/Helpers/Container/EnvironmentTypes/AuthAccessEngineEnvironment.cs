namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record AuthAccessEngineEnvironment(DatabaseContext Database) : IWebApi, IDatabase, IBusinessDomainEnvironment
{
    
}