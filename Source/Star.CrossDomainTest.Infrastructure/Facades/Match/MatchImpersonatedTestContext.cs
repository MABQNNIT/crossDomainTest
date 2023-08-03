namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    public class MatchImpersonatedTestContext : ImpersonatedTestContextBase<MatchFacades>
    {
        public MatchImpersonatedTestContext(MatchFacades facades) : base(facades)
        {
        }
    }
}