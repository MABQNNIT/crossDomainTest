namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(DatabaseContext Database, DatabaseContext StagingDatabase, BuildBatchJobContainerDelegate? EventPublisherBatchJob) : IBusinessDomainEnvironment, IWebApi, IDatabase;