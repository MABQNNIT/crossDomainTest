namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record StarLoginCertificateOidcEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database) : IWebApi, IDatabase;