using Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Ui;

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