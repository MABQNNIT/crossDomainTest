namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes
{
    public record BorgerkommunikationEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;
}