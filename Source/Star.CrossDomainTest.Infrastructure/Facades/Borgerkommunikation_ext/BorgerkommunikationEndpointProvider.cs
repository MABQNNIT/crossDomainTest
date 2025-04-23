namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation_ext
{
    public class BorgerkommunikationEndpointProvider : EndpointProviderBase, IBorgerkommunikationEndpointProvider
    {
        protected override string ApplicationName => "borgerkommunikation";
    }
}