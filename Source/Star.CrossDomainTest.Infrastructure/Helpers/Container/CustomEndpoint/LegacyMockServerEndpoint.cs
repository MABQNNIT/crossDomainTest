namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class LegacyMockServerEndpoint : CustomMockServerEndpointBase
{
    public LegacyMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ScriptFolder => "Legacy";
    public string GetEndpoint(string dockerEndpoint) => dockerEndpoint;
}