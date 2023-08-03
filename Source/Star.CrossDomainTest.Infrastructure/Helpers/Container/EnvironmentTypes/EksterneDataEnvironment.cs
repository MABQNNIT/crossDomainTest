using DotNet.Testcontainers.Containers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public record EksterneDataEnvironment(string ImageVersion, WebApiContainer? WebApi, DatabaseContext? Database, IContainer? EventPublisherBatchJob);