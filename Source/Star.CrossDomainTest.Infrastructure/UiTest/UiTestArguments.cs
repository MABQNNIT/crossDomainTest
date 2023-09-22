using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.UiTest;

public record UiTestArguments(TestExecutor TestExecutor, IPage Page, Uri BaseUri);