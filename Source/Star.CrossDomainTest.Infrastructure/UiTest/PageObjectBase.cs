using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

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

    protected async Task ClickAndWait(Func<Task> fn, int numberOfClicks = 2, int delayInMs = 500)
    {
        for (var i = 0; i < numberOfClicks; i++)
        {
            await fn();
            await Task.Delay(delayInMs);
        }
    }

    protected abstract string ExpectedTitleFragment { get; }

    public virtual async Task Goto()
    {
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString());
    }
}