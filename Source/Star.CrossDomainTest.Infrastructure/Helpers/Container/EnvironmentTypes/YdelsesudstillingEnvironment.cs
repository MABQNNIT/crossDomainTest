namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record YdelsesudstillingEnvironment(DatabaseContext? Database) : IBusinessDomainEnvironment, IWebApi, IDatabase;