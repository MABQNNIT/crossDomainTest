namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    public class EksterneDataImpersonatedTestContext : ImpersonatedTestContextBase<EksterneDataFacades>
    {
        public EksterneDataImpersonatedTestContext(EksterneDataFacades facades) : base(facades)
        {
        }
    }
}