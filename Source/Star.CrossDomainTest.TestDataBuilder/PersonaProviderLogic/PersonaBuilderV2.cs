using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

public class PersonaBuilderV2
{
    public static PersonaV2 BuildPersona(IEnumerable<BuilderInstruction> builderInstructions)
    {
        var givenName = GetParameterValue(builderInstructions, "WithPersonName", "givenName")?.ToString();
        var middleName = GetParameterValue(builderInstructions, "WithPersonName", "middleName")?.ToString();
        var surname = GetParameterValue(builderInstructions, "WithPersonName", "surname")?.ToString();

        string name = new[] { givenName, middleName, surname }.Where(x => x is not null).StringJoin(" ");

        if (string.IsNullOrWhiteSpace(name))
        {
            name = "Navneløs";
        }

        return new PersonaV2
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
