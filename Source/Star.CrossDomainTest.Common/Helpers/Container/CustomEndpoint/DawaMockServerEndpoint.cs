namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class DawaMockServerEndpoint : CustomMockServerEndpointBase
{
    public DawaMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ScriptFolder => "Dawa";
    public string GetEndpoint(string dockerEndpoint) => new($"{dockerEndpoint}/postnumre?landpostnumre");
}