using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;

public class JobnetTestContext : UiTestContextBase
{
    public JobnetTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<LogIndsidePage> GotoLoginSide()
    {
        LogIndsidePage fe = new LogIndsidePage(Arguments);
        await fe.Goto();
        return fe;
    }
}