namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    public class TaxonomyImpersonatedTestContext : ImpersonatedTestContextBase<TaxonomyFacades>
    {
        public TaxonomyImpersonatedTestContext(TaxonomyFacades facades) : base(facades)
        {
        }
    }
    //public class TaxonomyImpersonatedTestContext : IImpersonatedTestContext
    //{
    //    private readonly TaxonomyFacades _jobSearchFacades;

    //    public TaxonomyImpersonatedTestContext(TaxonomyFacades jobSearchFacades)
    //    {
    //        _jobSearchFacades = jobSearchFacades;
    //    }

    //    public async Task<T> Do<T>(Func<TaxonomyFacades, Task<T>> body)
    //    {
    //        return await body(_jobSearchFacades);
    //    }

    //    public async Task Do(Func<TaxonomyFacades, Task> body)
    //    {
    //        await body(_jobSearchFacades);
    //    }
    //}
}