namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record TaxonomyEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;