using System.Reflection;

namespace Star.CrossDomainTest.WebApp2.BusinessLogic.PersonaLogic;

public class MethodInvocation
{
    public required MethodInfo Method { get; set; }
    public required object?[] Arguments { get; set; }

    public override string ToString()
    {
        var args = string.Join(", ", Arguments.Select(a => a?.ToString() ?? "null"));
        return $"{Method.Name}({args})";
    }
}
