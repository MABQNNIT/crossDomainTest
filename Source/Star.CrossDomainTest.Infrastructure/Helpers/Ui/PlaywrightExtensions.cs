using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

public static class PlaywrightExtensions
{
    public static ILocator GetById(this IPage page, string id)
    {
        return page.Locator($"#{id}");
    }

    public static ILocator GetByName(this IPage page, string name)
    {
        return page.Locator($"[name='{name}']");
    }
}