namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public interface ICustomMockServerEndpoint
{
    string ScriptSubFolder { get; }
    string ScriptFolder { get; }
}