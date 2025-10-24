namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class LssPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "Arbejdsmarkedsstyrelsens Landssupport";

    protected LssPageObjectBase(UiTestArguments args) : base(args)
    {
    }
}