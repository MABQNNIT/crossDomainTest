namespace Star.CrossDomainTest.ClientApiGenerator;

public class ClientApiMethodInfo
{
    public string Name { get; set; }
    public string Async { get; set; } = "async ";
    public string Visibility { get; set; } = "public ";
    public string ReturnType { get; set; } = "Task ";
    public IEnumerable<ClientApiParameterInfo> Parameters { get; set; }

    public override string ToString()
    {
        return
            $"{Visibility}{Async}{ReturnType} {Name}({string.Join(",", Parameters.Select(p => $" {p.ParameterType} {p.Name}")).Trim()})";
    }
}