namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record JobSearchEnvironment(DatabaseContext? Database, BuildBatchJobContainerDelegate? BatchJobRunner) : IBusinessDomainEnvironment, IWebApi, IDatabase;
