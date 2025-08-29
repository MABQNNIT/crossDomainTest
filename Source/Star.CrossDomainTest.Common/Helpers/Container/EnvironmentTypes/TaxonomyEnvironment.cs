namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record TaxonomyEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;