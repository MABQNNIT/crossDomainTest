using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

public class PersonaBuilder
{
    public static Persona BuildPersona(IEnumerable<BuilderMethodInvocation> builderMethodInputs)
    {
        var givenName = GetParameterValue(builderMethodInputs, "WithPersonName", "givenName")?.ToString();
        var middleName = GetParameterValue(builderMethodInputs, "WithPersonName", "middleName")?.ToString();
        var surname = GetParameterValue(builderMethodInputs, "WithPersonName", "surname")?.ToString();

        string name = new[] { givenName, middleName, surname }.Where(x => x is not null).StringJoin(" ");

        if (string.IsNullOrWhiteSpace(name))
        {
            name = "Navneløs";
        }

        string description = builderMethodInputs.Select(x => x.MethodName).StringJoin(", ");

        return new Persona
        {
            Name = name,
            Description = description,
            BuilderMethodInvocations = builderMethodInputs.ToArray()
        };
    }

    private static object? GetParameterValue(IEnumerable<BuilderMethodInvocation> builderMethodInputs, string methodName, string parameterName)
    {
        var builderMethodInput = builderMethodInputs.FirstOrDefault(x => x.MethodName == methodName);

        if (builderMethodInput == null)
        {
            return null;
        }

        return builderMethodInput.Parameters.SingleOrDefault(x => x.Name == parameterName)?.Value;
    }
}
