namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation_ext
{
    public class EksternKommunikationEndpointProvider : EndpointProviderBase, IEksternKommunikationEndpointProvider
    {
        protected override string ApplicationName => "eksternkommunikation";
    }
}
