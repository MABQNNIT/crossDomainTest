using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

public class LssPageObjectBase<T> : PageObjectBase<T> where T : PageObjectBase<T>
{
    protected override string ExpectedTitleFragment => "Arbejdsmarkedsstyrelsens Landssupport";

    public LssPageObjectBase(UiTestArguments args) : base(args)
    {
    }
}