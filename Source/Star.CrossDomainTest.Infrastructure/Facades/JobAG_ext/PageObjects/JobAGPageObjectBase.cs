using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobAG_ext.PageObjects;

public abstract class JobAGPageObjectBase<T> where T : JobAGPageObjectBase<T>
{
    protected UiTestArguments Arguments { get; }

    protected JobAGPageObjectBase(UiTestArguments uiTestArguments)
    {
        Arguments = uiTestArguments;
    }

    protected async Task<TResult> Execute<TResult>(Func<UiTestArguments, Task<TResult>> action)
    {
        try
        {
            return await action(Arguments);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    protected async Task Execute(Func<UiTestArguments, Task> action)
    {
        try
        {
            await action(Arguments);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    protected static async Task<TResult> ExecuteStatic<TResult>(UiTestArguments arguments, Func<UiTestArguments, Task<TResult>> action)
    {
        try
        {
            return await action(arguments);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    protected static async Task ExecuteStatic(UiTestArguments arguments, Func<UiTestArguments, Task> action)
    {
        try
        {
            await action(arguments);
        }
        catch (Exception ex)
        {
            throw;
        }
    }
    /// <summary>
    /// Execute as last step of the test
    /// </summary>
    /// <returns></returns>
    public async Task LogOut()
    {
        var logUdButton = Arguments.Page.Locator("section a.nav-link[href]");
        await logUdButton.ClickAsync();
        await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 60000 });
    }

    /// <summary>
    /// Fills texts on the input element and waits one second
    /// </summary>
    /// <param name="inputElement"></param>
    /// <param name="text"></param>
    /// <returns>Filled textbox</returns>
    public async Task InputText(ILocator inputElement, string text)
    {
        await inputElement.WaitForAsync(new() { Timeout = 10000 });
        await inputElement.FillAsync(text);

        await Arguments.Page.WaitForTimeoutAsync(1000);
    }

    /// <summary>
    /// Gets the result from submitted forms
    /// </summary>
    /// <param name="args"></param>
    /// <returns>true/false</returns>
    public async Task<bool> GetFormResult(UiTestArguments args)
    {
        // Confirm Job Ad is created 
        return await args.Page.Locator("div.alert.alert-success").IsVisibleAsync();
    }
}