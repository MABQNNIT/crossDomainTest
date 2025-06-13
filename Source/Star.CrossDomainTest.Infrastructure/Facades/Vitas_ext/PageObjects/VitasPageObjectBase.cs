using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public abstract class VitasPageObjectBase<T> where T : VitasPageObjectBase<T>
{
    protected UiTestArguments Arguments { get; }

    protected VitasPageObjectBase(UiTestArguments uiTestArguments)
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
            // Add any VITAS-specific error handling here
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
            // Add any VITAS-specific error handling here
            throw;
        }
    }
}