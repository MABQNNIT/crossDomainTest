using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

public class CvPage : LssPageObjectBase<CvPage>
{
    private readonly UiTestArguments _arguments;

    public CvPage(UiTestArguments arguments) : base(arguments)
    {
        _arguments = arguments;
    }

    public async Task<string> GetTextByTestId(string testId)
    {
        ILocator locator = _arguments.Page.GetByTestId(testId);
        string text = await locator.InnerTextAsync();
        return text.Trim();
    }
}