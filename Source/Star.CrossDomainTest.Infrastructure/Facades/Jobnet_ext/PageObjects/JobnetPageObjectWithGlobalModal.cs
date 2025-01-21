namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public abstract class JobnetPageObjectWithGlobalModal<T> : JobnetPageObjectBase<T> where T : PageObjectBase<T>
{
    public MoedebookingModal Moedebooking { get; }

    protected JobnetPageObjectWithGlobalModal(UiTestArguments args) : base(args)
    {
        Moedebooking = new MoedebookingModal(args);

    }
}