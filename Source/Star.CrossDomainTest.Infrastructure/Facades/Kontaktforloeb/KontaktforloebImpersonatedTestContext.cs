namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    public class KontaktforloebImpersonatedTestContext : ImpersonatedTestContextBase<KontaktforloebFacades>
    {
        public KontaktforloebImpersonatedTestContext(KontaktforloebFacades facades) : base(facades)
        {
        }
    }
}
