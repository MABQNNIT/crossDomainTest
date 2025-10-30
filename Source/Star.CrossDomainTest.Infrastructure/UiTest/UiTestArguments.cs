using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.UiTest;

public record UiTestArguments(TestExecutor TestExecutor, IPlaywright Playwright, IBrowser Browser, IPage Page, Uri BaseUri, string? Device);