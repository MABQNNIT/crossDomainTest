namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public interface ICustomMockServerEndpoint
{
    //DockerMockedServer Component { get; }
    string ScriptSubFolder { get; }
    string ResponseExtension { get; }
    string ScriptFolder { get; }
}