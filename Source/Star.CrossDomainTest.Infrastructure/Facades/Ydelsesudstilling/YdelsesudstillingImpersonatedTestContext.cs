namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    public class YdelsesudstillingImpersonatedTestContext : ImpersonatedTestContextBase<YdelsesudstillingFacades>
    {
        public YdelsesudstillingImpersonatedTestContext(YdelsesudstillingFacades facades) : base(facades)
        {
        }
    }
}
