namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class DfdgMockServerEndpoint : CustomMockServerEndpointBase
{
    public DfdgMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ScriptFolder => "Dfdg";
}