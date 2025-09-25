using Star.CrossDomainTest.Common.BuilderInvocation;
using Star.CrossDomainTest.Common.PersonaProviderLogic;
using System.Reflection;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    internal static class ArgumentBuilder
    {
        public static object?[] BuildArguments(IEnumerable<ParameterValue> parameters, ParameterInfo[] parameterInfos)
        {
            List<object?> arguments = new List<object?>();

            foreach (var parameter in parameters)
            {
                if (parameter.Value == null)
                {
                    arguments.Add(null);
                }
                else
                {
                    Type type = parameterInfos.Single(x => x.Name == parameter.Name).ParameterType;

                    object? value = ValueConverter.ConvertFromString(parameter.Value, type);
                    arguments.Add(value);
                }
            }

            return arguments.ToArray();
        }
    }
}