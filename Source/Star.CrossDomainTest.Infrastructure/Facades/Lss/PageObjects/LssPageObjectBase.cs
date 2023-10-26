using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

public class LssPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "Arbejdsmarkedsstyrelsens Landssupport";
    private readonly IPage _page;

    public LssPageObjectBase(UiTestArguments args) : base(args)
    {
        _page = args.Page;
    }

    public async Task<string> GetHtml() => await _page.ContentAsync();
}