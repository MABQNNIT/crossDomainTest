namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record MedlemskabstilknytningEnvironment(DatabaseContext Database) : IWebApi, IDatabase, IBusinessDomainEnvironment;