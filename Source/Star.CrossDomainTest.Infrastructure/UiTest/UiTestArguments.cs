using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.UiTest;

public record UiTestArguments(TestExecutor TestExecutor, IPlaywright Playwright, IBrowser Browser, IPage Page, Uri BaseUri);