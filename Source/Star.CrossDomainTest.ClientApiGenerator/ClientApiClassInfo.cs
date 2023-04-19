namespace Star.CrossDomainTest.ClientApiGenerator;

public class ClientApiClassInfo
{
    public string Name { get; set; }
    public string NameSpace { get; set; }
    public IEnumerable<ClientApiMethodInfo> Methods { get; set; }
}