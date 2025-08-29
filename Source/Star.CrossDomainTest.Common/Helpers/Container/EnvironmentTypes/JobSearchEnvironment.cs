namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record JobSearchEnvironment(DatabaseContext Database, BuildBatchJobContainerDelegate? BatchJobRunner) : IBusinessDomainEnvironment, IWebApi, IDatabase;
