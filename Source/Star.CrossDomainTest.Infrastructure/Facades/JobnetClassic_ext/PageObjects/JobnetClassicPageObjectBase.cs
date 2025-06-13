using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public abstract class JobnetClassicPageObjectBase<T> where T : JobnetClassicPageObjectBase<T>
{
    protected UiTestArguments Arguments { get; }

    protected JobnetClassicPageObjectBase(UiTestArguments uiTestArguments)
    {
        Arguments = uiTestArguments;
    }

    protected async Task<TResult> Execute<TResult>(Func<UiTestArguments, Task<TResult>> action)
    {
        return await action(Arguments);
    }

    protected async Task Execute(Func<UiTestArguments, Task> action)
    {
        await action(Arguments);
    }
}