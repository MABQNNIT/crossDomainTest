using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class LssPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "Arbejdsmarkedsstyrelsens Landssupport";
    private readonly IPage _page;

    protected LssPageObjectBase(UiTestArguments args) : base(args)
    {
        _page = args.Page;
    }

    public Task<string> GetHtml() => _page.ContentAsync();
}