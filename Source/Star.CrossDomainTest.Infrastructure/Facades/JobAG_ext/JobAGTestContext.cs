using Microsoft.Extensions.Configuration;
using Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;
using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext;

public class JobAGTestContext : UiTestContextBase
{
    private static readonly IConfigurationRoot Config = ConfigurationHelper.GetStarConfigurationRoot();
    public JobAGTestContext(UiTestArguments arguments) : base(arguments)
    {

    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage frontPage = new FrontPage(Arguments);
        await frontPage.Goto();
        return frontPage;
    }

    public static string GetJobAGUsername()
    {
        return Config.GetSection("JobAG").GetValue<string>("Username") ?? throw new ApplicationException("Vitas:Username not found in configuration");
    }

    public static string GetJobAGPassword()
    {
        return Config.GetSection("JobAG").GetValue<string>("Password") ?? throw new ApplicationException("Vitas:Password not found in configuration");
    }
}