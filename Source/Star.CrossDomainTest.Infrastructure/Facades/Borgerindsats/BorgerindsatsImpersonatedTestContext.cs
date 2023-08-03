namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    public class BorgerindsatsImpersonatedTestContext : ImpersonatedTestContextBase<BorgerindsatsFacades>
    {
        public BorgerindsatsImpersonatedTestContext(BorgerindsatsFacades facades) : base(facades)
        {
        }
    }
}
