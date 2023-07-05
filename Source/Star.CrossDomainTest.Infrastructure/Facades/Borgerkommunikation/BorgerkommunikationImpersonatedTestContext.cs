namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    public class BorgerkommunikationImpersonatedTestContext : ImpersonatedTestContextBase<BorgerkommunikationFacades>
    {
        public BorgerkommunikationImpersonatedTestContext(BorgerkommunikationFacades facades) : base(facades)
        {
        }
    }
}
