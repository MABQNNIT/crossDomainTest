using Star.CrossDomainTest.Infrastructure.Facades.Jobnet.PageObjects;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet;

public class JobnetTestContext : UiTestContextBase
{
    public JobnetTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<HomePage> GotoHomePage()
    {
        HomePage fe = new HomePage(Arguments);
        await fe.Goto();
        return fe;
    }
}