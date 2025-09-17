namespace Star.CrossDomainTest.Common.Helpers.Container.CustomEndpoint;

public class JobnetMockServerEndpoint : CustomMockServerEndpointBase
{
    public JobnetMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ScriptFolder => "Jobnet";
}