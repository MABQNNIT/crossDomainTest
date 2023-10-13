using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet.PageObjects;

public abstract class JobnetPageObjectWithMenuBase<T> : JobnetPageObjectBase<T> where T : PageObjectBase<T>
{
    public JobnetMenu Menu { get; }

    protected JobnetPageObjectWithMenuBase(UiTestArguments args) : base(args)
    {
        Menu = new JobnetMenu(args);
#if(DEBUG)
        Thread.Sleep(2000); //making things go slow - only for DEMO purpose.
#endif
    }
}