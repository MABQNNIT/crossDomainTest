namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.CustomEndpoint;

public class AmPortalMockServerEndpoint : CustomMockServerEndpointBase
{
    public AmPortalMockServerEndpoint(string scriptSubFolder) : base(scriptSubFolder)
    {
    }

    public override string ScriptFolder => "AmPortal";
    public string GetEndpoint(string dockerEndpoint) => new($"{dockerEndpoint}postnumre?landpostnumre");
}