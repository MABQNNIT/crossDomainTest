namespace Star.CrossDomainTest.Infrastructure.UiTest;

/// <summary>
/// Implementation of PageObject design pattern: https://playwright.dev/dotnet/docs/pom and https://martinfowler.com/bliki/PageObject.html 
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class PageObjectBase<T> where T : PageObjectBase<T>
{
    protected UiTestArguments Arguments { get; }

    protected PageObjectBase(UiTestArguments arguments)
    {
        Arguments = arguments;

    }

    protected abstract string ExpectedTitleFragment { get; }

    public virtual async Task Goto()
    {
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
        //var title = await Arguments.Page.TitleAsync();
        //if (!title.Contains(ExpectedTitleFragment))
        //{
        //    throw new Exception($"Expected title fragment '{ExpectedTitleFragment}' not found on current page. Actual: '{title}'");
        //}
    }
}