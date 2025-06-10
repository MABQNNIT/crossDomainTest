using Star.CrossDomainTest.WebApp2.DomainModel;

namespace Star.CrossDomainTest.WebApp2.BusinessLogic.PersonaLogic;

internal class PersonaBuilder
{
    public static Persona BuildPersona(IEnumerable<BuilderMethodInput> builderMethodInputs)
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
            BuilderMethodInputs = builderMethodInputs.ToArray()
        };
    }

    private static object? GetParameterValue(IEnumerable<BuilderMethodInput> builderMethodInputs, string methodName, string parameterName)
    {
        var builderMethodInput = builderMethodInputs.FirstOrDefault(x => x.MethodName == methodName);

        if (builderMethodInput == null)
        {
            return null;
        }

        return builderMethodInput.Parameters.SingleOrDefault(x => x.Name == parameterName)?.Value;
    }
}
