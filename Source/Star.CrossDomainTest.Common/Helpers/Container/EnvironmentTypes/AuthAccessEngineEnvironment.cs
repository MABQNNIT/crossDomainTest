namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record AuthAccessEngineEnvironment(DatabaseContext Database) : IWebApi, IDatabase, IBusinessDomainEnvironment
{
    
}