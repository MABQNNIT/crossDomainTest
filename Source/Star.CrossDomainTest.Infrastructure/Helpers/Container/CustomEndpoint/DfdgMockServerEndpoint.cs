namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class DfdgMockServerEndpoint : CustomMockServerEndpointBase
{
    public DfdgMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ResponseExtension => ".xml";

    public override string ScriptFolder => "Dfdg";
    public string GetEndpoint(string dockerEndpoint) => dockerEndpoint;
}