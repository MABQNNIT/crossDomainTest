using Star.CrossDomainTest.Infrastructure.UiTest;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Ui;

public abstract class UiTestContextBase 
{
    protected UiTestArguments Arguments { get; }
    
    protected UiTestContextBase(UiTestArguments arguments)
    {
        Arguments = arguments;
    }
}