namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;


public record EksternKommunikationEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;