using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

public class StatusPage : LssPageObjectBase<StatusPage>
{
    private readonly ILocator _visCvLink;

    public StatusPage(UiTestArguments arguments) : base(arguments)
    {
        _visCvLink = Arguments.Page.GetByText("Vis CV");
    }

    public async Task<CvPage> VisCv()
    {
        await _visCvLink.ClickAsync();
        return new CvPage(Arguments);
    }
}