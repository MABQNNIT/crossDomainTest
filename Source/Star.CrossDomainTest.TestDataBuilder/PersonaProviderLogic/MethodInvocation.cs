using System.Reflection;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

internal class MethodInvocation
{
    public required MethodInfo Method { get; set; }
    public required object?[] Arguments { get; set; }

    public override string ToString()
    {
        var args = string.Join(", ", Arguments.Select(a => a?.ToString() ?? "null"));
        return $"{Method.Name}({args})";
    }
}
