namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;

public class TaxonomyAdminPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "Taxonomy Admin";

    public TaxonomyAdminPageObjectBase(UiTestArguments args) : base(args)
    {
    }
}