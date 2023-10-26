namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public interface IBff
{
    WebApiContainer? BackendForFrontend { get; }
}