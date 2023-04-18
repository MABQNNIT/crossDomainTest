namespace Star.CrossDomainTest.ClientApiGenerator;

public class ClientApiClassInfo
{
    public string Name { get; set; }
    public string NameSpace { get; set; }
    public IEnumerable<ClientApiMethodInfo> Methods { get; set; }
}

public class ClientApiMethodInfo
{
    public string Name { get; set; }
    public string Async => "async "; // { get; set; }
    public string Visibility => "public "; // { get; set; }
    public string ReturnType => "Task "; // { get; set; }
}