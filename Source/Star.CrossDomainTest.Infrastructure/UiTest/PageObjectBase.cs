using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.UiTest;

public abstract class PageObjectBase<T> where T : PageObjectBase<T>
{
    private readonly IContainerEnvironmentBuilder _environment;
    private readonly IEventMonitor _eventMonitor;

    protected UiTestArguments Arguments { get; }

    //TODO: Fjern denne når tiden er inde
    protected PageObjectBase(UiTestArguments arguments)
    {
        Arguments = arguments;
    }

    protected PageObjectBase(UiTestArguments arguments, IContainerEnvironmentBuilder environment, IEventMonitor eventMonitor)
    {
        Arguments = arguments;
        _environment = environment;
        _eventMonitor = eventMonitor;
    }

    protected async Task PerformUiAction(Func<IPage, Task> pageAction)
    {
        var scope = await _eventMonitor.StartScope(_environment);
        await pageAction(Arguments.Page);
        await scope.WaitForAllEventsToComplete();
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