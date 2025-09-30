using Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.TaxonomyAdmin_ext;

public class TaxonomyAdminTestContext : UiTestContextBase
{
    public TaxonomyAdminTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage frontPage = new FrontPage(Arguments);
        await frontPage.Goto();
        return frontPage;
    }
}