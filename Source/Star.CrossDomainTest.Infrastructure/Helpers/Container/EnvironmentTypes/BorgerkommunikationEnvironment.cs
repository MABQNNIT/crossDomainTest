namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record BorgerkommunikationEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;
}