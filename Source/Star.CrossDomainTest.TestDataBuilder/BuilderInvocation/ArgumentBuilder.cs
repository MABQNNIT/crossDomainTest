using System.ComponentModel;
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

                    if (type == parameter.Value.GetType())
                    {
                        arguments.Add(parameter.Value);
                    }
                    else
                    {
                        TypeConverter typeConverter = TypeDescriptor.GetConverter(type);
                        object? value = typeConverter.ConvertFromString(parameter.Value.ToString());
                        arguments.Add(value);
                    }
                }
            }

            return arguments.ToArray();
        }
    }
}