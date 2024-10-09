namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public abstract class JobnetPageObjectWithMenuBase<T> : JobnetPageObjectBase<T> where T : PageObjectBase<T>
{
    public JobnetMenu Menu { get; }

    protected JobnetPageObjectWithMenuBase(UiTestArguments args) : base(args)
    {
        Menu = new JobnetMenu(args);

    }
}