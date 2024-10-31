using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.UiTest;

/// <summary>
/// 
/// </summary>
/// <param name="TestExecutor"></param>
/// <param name="Playwright"></param>
/// <param name="Browser"></param>
/// <param name="Page"></param>
/// <param name="BaseUri"></param>
/// <param name="IsHeadLess">If true, the test runner will not display any browser</param>
public record UiTestArguments(TestExecutor TestExecutor, IPlaywright Playwright, IBrowser Browser, IPage Page, Uri BaseUri, bool IsHeadLess);