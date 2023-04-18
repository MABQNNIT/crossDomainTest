namespace Star.CrossDomainTest.SourceGenerator;

public class FacadeInfo
{
    public string FacadeName => $"{OriginalTypeName}Facade";

    public string OriginalTypeName { get; set; }

    public IEnumerable<string> Methods { get; set; }
}