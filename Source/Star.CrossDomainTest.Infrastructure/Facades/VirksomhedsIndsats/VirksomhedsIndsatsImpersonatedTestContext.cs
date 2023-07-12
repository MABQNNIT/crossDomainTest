namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    public class VirksomhedsIndsatsImpersonatedTestContext : ImpersonatedTestContextBase<VirksomhedsIndsatsFacades>
    {
        public VirksomhedsIndsatsImpersonatedTestContext(VirksomhedsIndsatsFacades facades) : base(facades)
        {
        }
    }
}
