using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext;

public static class JobnetUtils
{
    public static async Task ClickCheckBoxLabelAsync(IPage page, ILocator locator)
    {
        var checkboxId = await locator.GetAttributeAsync("id");

        // Use the retrieved ID to locate and click the associated label
        var label = page.Locator($"label[for='{checkboxId}']");
        await label.ClickAsync();
    }
}
