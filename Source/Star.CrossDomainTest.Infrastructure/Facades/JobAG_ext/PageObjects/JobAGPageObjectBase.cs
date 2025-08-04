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
}