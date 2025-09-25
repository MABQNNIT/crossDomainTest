using Star.CrossDomainTest.Common.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

public class PersonaBuilder
{
    public static Persona BuildPersona(IEnumerable<BuilderInstruction> builderInstructions)
    {
        var givenName = GetParameterValue(builderInstructions, "WithPersonName", "givenName")?.ToString();
        var middleName = GetParameterValue(builderInstructions, "WithPersonName", "middleName")?.ToString();
        var surname = GetParameterValue(builderInstructions, "WithPersonName", "surname")?.ToString();

        string name = new[] { givenName, middleName, surname }.Where(x => x is not null).StringJoin(" ");

        if (string.IsNullOrWhiteSpace(name))
        {
            name = "Navneløs";
        }

        return new Persona
        {
            Name = name,
            BuilderInstructions = builderInstructions.ToArray()
        };
    }

    private static object? GetParameterValue(IEnumerable<BuilderInstruction> builderInstructions, string methodName, string parameterName)
    {
        var builderMethodInput = builderInstructions.FirstOrDefault(x => x.MethodName == methodName);

        if (builderMethodInput == null)
        {
            return null;
        }

        return builderMethodInput.Parameters.SingleOrDefault(x => x.Name == parameterName)?.Value;
    }
}
