namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record MedlemskabstilknytningEnvironment(DatabaseContext Database) : IWebApi, IDatabase, IBusinessDomainEnvironment;