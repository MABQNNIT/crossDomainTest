namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IActiveEnvironments
{
    bool HasJobSearch { get; }
    bool HasEksternKommunikation { get; }
    bool HasEksterneData { get; }
    bool HasBorgerkommunikation { get; }
    bool HasVisiteringOgStatus { get; }
    bool HasKomposit { get; }
    bool HasKontaktforloeb { get; }
    bool HasBorgerindsats { get; }
    bool HasVirksomhedsIndsats { get; }
    bool HasMatch { get; }
    bool HasYdelsesudstilling { get; }
    bool HasAuthAccessEngine { get; }
    bool HasTaxonomy { get; }
    bool HasMedlemskabstilknytning { get; }
}