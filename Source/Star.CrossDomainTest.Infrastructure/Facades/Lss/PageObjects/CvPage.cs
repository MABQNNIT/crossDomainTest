using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

public class CvPage : LssPageObjectBase<CvPage>
{
    private readonly UiTestArguments _arguments;

    public CvPage(UiTestArguments arguments) : base(arguments)
    {
        _arguments = arguments;
    }

    public async Task<string> GetTextByHeading(string heading)
    {
        ILocator locator = _arguments.Page.Locator("strong", new PageLocatorOptions { HasText = heading }).Locator("..").First;
        string text = await locator.InnerTextAsync();
        return text.Substring(heading.Length).Trim();
    }
}