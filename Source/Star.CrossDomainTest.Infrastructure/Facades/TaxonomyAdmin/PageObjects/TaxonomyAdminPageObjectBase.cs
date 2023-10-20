using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin.PageObjects;

public class TaxonomyAdminPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "Taxonomy Admin";

    public TaxonomyAdminPageObjectBase(UiTestArguments args) : base(args)
    {
    }
}