namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record StarLoginCertificateOidcEnvironment(DatabaseContext? Database) : IWebApi, IDatabase;