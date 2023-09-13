namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public interface IEnvironment
{
    IEnumerable<EventReceiverContainer?> GetEventReceiverContainers();
    WebApiContainer? GetWebApi();
}