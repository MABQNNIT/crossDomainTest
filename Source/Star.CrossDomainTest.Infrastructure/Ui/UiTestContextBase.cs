namespace Star.CrossDomainTest.Infrastructure.Ui;

public abstract class UiTestContextBase 
{
    protected UiTestArguments Arguments { get; }
    
    protected UiTestContextBase(UiTestArguments arguments)
    {
        Arguments = arguments;
    }
}