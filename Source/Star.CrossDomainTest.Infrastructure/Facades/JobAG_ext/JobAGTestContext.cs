using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext;

public class JobAGTestContext : UiTestContextBase
{
    public JobAGTestContext(UiTestArguments arguments) : base(arguments)
    {

    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage frontPage = new FrontPage(Arguments);
        await frontPage.Goto();
        return frontPage;
    }
}