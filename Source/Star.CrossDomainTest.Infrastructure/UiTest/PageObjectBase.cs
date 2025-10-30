using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Star.CrossDomainTest.Common.Helpers.Interfaces;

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

    /// <summary>
    /// This method ensures that we wait for any side effects (e.g. messages on the eventbroker).
    /// Use: when you trigger a function that writes data. 
    /// No need to use: then you trigger a readonly function
    /// </summary>
    /// <typeparam name="TPage"></typeparam>
    /// <param name="pageAction"></param>
    /// <param name="waitForEventsToComplete"></param>
    /// <returns></returns>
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

    protected async Task<TValue> Execute<TValue>(Func<Task<TValue>> func, bool waitForEventsToComplete = true)
    {
        IEventMonitor eventMonitor = Arguments.TestExecutor.ServiceProvider.GetRequiredService<IEventMonitor>();
        IEventMonitorScope scope = await eventMonitor.StartScope(Arguments.TestExecutor.Environment);
        TValue returnValue = await func();
        if (waitForEventsToComplete)
        {
            await scope.WaitForAllEventsToComplete();
        }
        return returnValue;
    }

    /// <summary>
    /// This method ensures that we wait for any side effects (e.g. messages on the eventbroker).
    /// Use: when you trigger a function that writes data. 
    /// No need to use: then you trigger a readonly function
    /// </summary>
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

    /// <summary>
    /// Fills texts on the input element and waits one second
    /// </summary>
    /// <param name="inputElement"></param>
    /// <param name="text"></param>
    /// <returns>Textbox with content</returns>
    protected async Task InputTextAndWait(ILocator inputElement, string text, int delayInMs = 1000)
    {
        await inputElement.WaitForAsync(new() { Timeout = 10000 });
        await inputElement.FillAsync(text);

        await Task.Delay(delayInMs);
    }

    protected abstract string ExpectedTitleFragment { get; }

    /// <summary>
    /// Checks for cookie consent dialog and accepts cookie policy if it's visible
    /// </summary>
    /// <returns></returns>
    public virtual async Task AcceptCookies()
    {
        try
        {
            var hasCookieDialog = await Arguments.Page.Locator("dialog:has(button#cc-b-acceptall)").IsVisibleAsync();
            if (hasCookieDialog)
            {
                var acceptButton = Arguments.Page.Locator("#cc-b-acceptall");
                await ClickAndWait(() => acceptButton.ClickAsync(), 1, 2000);
            }
        }
        catch (TimeoutException)
        {
            //Attempt to continue, if timeout should occur.
        }
    }

    public virtual async Task Goto()
    {
        await Arguments.Page.GotoAsync(Arguments.BaseUri.ToString()).WaitAsync(TimeSpan.FromSeconds(60));
    }

    public Task<string> GetHtml() => Arguments.Page.ContentAsync();

    public async Task<bool> DoesObjectWithTestIdExist(string testId)
    {
        var element = Arguments.Page.GetByTestId(testId);
        var count = await element.CountAsync();
        return count > 0;
    }

    public string? Device => Arguments.Device;
}