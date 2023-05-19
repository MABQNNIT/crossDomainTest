namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class AnkiroManagementMockServerEndpoint : CustomMockServerEndpointBase
{
    public AnkiroManagementMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ResponseExtension => ".xml";
    public override string ScriptFolder => "Ankiro/Management";
    public string GetEndpoint(string dockerHttpEndpoint) => new($"{dockerHttpEndpoint}Services/ManagementWebService.svc");
}