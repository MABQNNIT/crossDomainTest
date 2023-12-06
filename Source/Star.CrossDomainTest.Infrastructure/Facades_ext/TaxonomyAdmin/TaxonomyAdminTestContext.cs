using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin;

public class TaxonomyAdminTestContext : UiTestContextBase
{
    public TaxonomyAdminTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage fe = new FrontPage(Arguments);
        await fe.Goto();
        return fe;
    }
}