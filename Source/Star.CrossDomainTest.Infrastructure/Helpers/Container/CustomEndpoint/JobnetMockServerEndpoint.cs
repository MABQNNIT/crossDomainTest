namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class JobnetMockServerEndpoint : CustomMockServerEndpointBase
{
    public JobnetMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ScriptFolder => "Jobnet";
    public string GetEndpoint(string dockerEndpoint) => dockerEndpoint;
}