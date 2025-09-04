using Star.CrossDomainTest.Common.Helpers.Container.BuilderExtensions;

namespace Star.CrossDomainTest.Common.Helpers.Container;

public static class ContainerEnvironmentBuilderFactory
{
    public static IContainerEnvironmentBuilder CreateEmpty()
    {
        return new ContainerEnvironmentBuilder();
    }

    public static IContainerEnvironmentBuilder CreateFull()
    {
        return CreateEmpty()
            .WithJobSearch()
            .WithEksternKommunikation()
            .WithEksterneData()
            .WithKomposit()
            .WithTaxonomy()
            .WithBorgerkommunikation()
            .WithVisiteringOgStatus()
            .WithKontaktforloeb()
            .WithBorgerindsats()
            .WithVirksomhedsindsats()
            .WithMatch()
            .WithYdelsesudstilling()
            .WithMedlemskabstilknytning()
            .WithAuthAccessEngine(); ;
    }
}