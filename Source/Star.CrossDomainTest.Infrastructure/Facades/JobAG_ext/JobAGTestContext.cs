using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext;

public class JobAGTestContext
{
    private readonly UiTestArguments _arguments;

    public JobAGTestContext(UiTestArguments arguments)
    {
        _arguments = arguments;
    }

    public Task<FrontPage> GotoFrontPage()
    {
        return FrontPage.NavigateTo(_arguments);
    }
}