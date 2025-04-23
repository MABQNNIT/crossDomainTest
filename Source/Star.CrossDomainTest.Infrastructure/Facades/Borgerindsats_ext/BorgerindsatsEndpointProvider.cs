namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats_ext
{
    public class BorgerindsatsEndpointProvider : EndpointProviderBase, IBorgerindsatsEndpointProvider
    {
        protected override string ApplicationName => "borgerindsats";
    }
}