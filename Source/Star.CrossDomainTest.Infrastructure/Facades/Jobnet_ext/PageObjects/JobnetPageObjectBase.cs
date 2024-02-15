namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class JobnetPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "jobnet";

    public JobnetPageObjectBase(UiTestArguments args) : base(args)
    {
    }
}