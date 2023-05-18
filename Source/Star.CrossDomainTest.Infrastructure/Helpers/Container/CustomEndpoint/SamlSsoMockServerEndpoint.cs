namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class SamlSsoMockServerEndpoint : CustomMockServerEndpointBase
{
    public SamlSsoMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ScriptFolder => "SamlSso";
    public string GetEndpoint(string dockerEndpoint) => new($"{dockerEndpoint}postnumre?landpostnumre");
}