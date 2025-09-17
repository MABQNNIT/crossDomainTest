namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record YdelsesudstillingEnvironment(DatabaseContext Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;