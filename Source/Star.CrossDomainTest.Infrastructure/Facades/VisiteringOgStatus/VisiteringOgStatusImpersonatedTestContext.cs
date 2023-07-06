namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    public class VisiteringOgStatusImpersonatedTestContext : ImpersonatedTestContextBase<VisiteringOgStatusFacades>
    {
        public VisiteringOgStatusImpersonatedTestContext(VisiteringOgStatusFacades facades) : base(facades)
        {
        }
    }
}
