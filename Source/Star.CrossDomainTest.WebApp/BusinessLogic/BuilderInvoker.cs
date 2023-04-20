using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.WebApp.DomainModel;
using System.ComponentModel;
using System.Reflection;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public class BuilderInvoker
    {
        public async Task Invoke(IEnumerable<MethodCall> methodsCalls)
        {
            await InvokeBuilder(methodsCalls.ToArray());
        }

        private async Task InvokeBuilder(IEnumerable<MethodCall> methodCalls)
        {
            TestPersonBuilder builder = TestPersonBuilder.Create();
            foreach (MethodCall methodCall in methodCalls)
            {
                MethodInfo method = builder.GetType().GetMethods().Single(x => x.ToString()!.Hash() == methodCall.MethodId);

                object?[] arguments = BuildArguments(methodCall.Parameters, method.GetParameters());
                method.Invoke(builder, arguments);
            }
            await builder.Build();
        }

        private object?[] BuildArguments(IEnumerable<ParameterValue> parameters, ParameterInfo[] parameterInfos)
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
                    TypeConverter typeConverter = TypeDescriptor.GetConverter(type);
                    object? value = typeConverter.ConvertFromString(parameter.Value);
                    arguments.Add(value);
                }
            }

            return arguments.ToArray();
        }
    }
}
