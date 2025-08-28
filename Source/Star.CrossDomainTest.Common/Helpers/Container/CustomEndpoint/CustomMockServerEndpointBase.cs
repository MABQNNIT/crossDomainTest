namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public abstract class CustomMockServerEndpointBase : ICustomMockServerEndpoint
{
    public string ScriptSubFolder { get; }
    public abstract string ScriptFolder { get; }

    protected CustomMockServerEndpointBase(string scriptSubFolder)
    {
        ScriptSubFolder = scriptSubFolder;
    }
}