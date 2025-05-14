using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext;

public class LssTestContext : UiTestContextBase
{
    public LssTestContext(UiTestArguments arguments) : base(arguments)
    {
    }

    public async Task<FrontPage> GotoFrontPage()
    {
        FrontPage fe = new FrontPage(Arguments);
        await fe.Goto();
        //var v = await fe.GetHtml();
        //throw new Exception(Arguments.BaseUri.ToString() + v);
        return fe;
    }
}