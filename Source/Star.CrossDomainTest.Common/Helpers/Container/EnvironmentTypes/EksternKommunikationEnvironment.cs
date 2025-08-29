namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;


public record EksternKommunikationEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;