using FrontPage = Star.CrossDomainTest.Infrastructure.Facades_ext.TaxonomyAdmin.PageObjects.FrontPage;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext;

public class TaxonomyAdminTestContext : UiTestContextBase
{
    public TaxonomyAdminTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage fe = new(Arguments);
        await fe.Goto();
        return fe;
    }
}