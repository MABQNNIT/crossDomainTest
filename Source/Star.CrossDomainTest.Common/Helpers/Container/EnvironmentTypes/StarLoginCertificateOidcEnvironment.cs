namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record StarLoginCertificateOidcEnvironment(DatabaseContext Database) : IWebApi, IDatabase;