namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes;

public interface IBusinessDomainEnvironment
{
    IEnumerable<EventReceiverContainer?> GetEventReceiverContainers();
    IWebApi GetWebApi();
}