using Microsoft.Extensions.DependencyInjection;

namespace Star.CrossDomainTest.Infrastructure.UiTest;

public abstract class PageObjectBase<T> where T : PageObjectBase<T>
{
    protected UiTestArguments Arguments { get; }

    protected PageObjectBase(UiTestArguments arguments)
    {
        Arguments = arguments;
    }

    protected async Task<TPage> Execute<TPage>(Func<UiTestArguments, Task<TPage>> pageAction, bool waitForEventsToComplete = true) where TPage : PageObjectBase<TPage>
    {
        IEventMonitor eventMonitor = Arguments.TestExecutor.ServiceProvider.GetRequiredService<IEventMonitor>();
        IEventMonitorScope scope = await eventMonitor.StartScope(Arguments.TestExecutor.Environment);
        TPage page = await pageAction(Arguments);
        if (waitForEventsToComplete)
        {
            await scope.WaitForAllEventsToComplete();
        }

        return page;
    }

    protected async Task Execute(Func<UiTestArguments, Task> pageAction, bool waitForEventsToComplete = true)
    {
        IEventMonitor eventMonitor = Arguments.TestExecutor.ServiceProvider.GetRequiredService<IEventMonitor>();
        IEventMonitorScope scope = await eventMonitor.StartScope(Arguments.TestExecutor.Environment);
        await pageAction(Arguments);
        if (waitForEventsToComplete)
        {
            await scope.WaitForAllEventsToComplete();
        }
    }

    protected abstract string ExpectedTitleFragment { get; }

    public virtual async Task Goto()
    {
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
    }
}