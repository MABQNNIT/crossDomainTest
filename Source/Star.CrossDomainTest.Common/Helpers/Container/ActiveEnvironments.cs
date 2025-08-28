namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class ActiveEnvironments : IActiveEnvironments
{
    public bool HasJobSearch { get; set; }
    public bool HasEksternKommunikation { get; set; }
    public bool HasEksterneData { get; set; }
    public bool HasBorgerkommunikation { get; set; }
    public bool HasVisiteringOgStatus { get; set; }
    public bool HasKontaktforloeb { get; set; }
    public bool HasBorgerindsats { get; set; }
    public bool HasVirksomhedsIndsats { get; set; }
    public bool HasMatch { get; set; }
    public bool HasYdelsesudstilling { get; set; }
    public bool HasAuthAccessEngine { get; set; }
    public bool HasMedlemskabstilknytning { get; set; }

    public bool HasKomposit { get; set; }

    public bool HasTaxonomy { get; set; }
}