namespace Star.CrossDomainTest.Infrastructure.Facades
{
    public interface IFacades
    {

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