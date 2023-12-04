using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.WebApp.DomainModel;
using System.ComponentModel;
using System.Reflection;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public class BuilderInvoker
    {
        public async Task<TestPerson> Invoke(IEnumerable<MethodCall> methodsCalls, IContainerEnvironment environment)
        {
            return await InvokeBuilder(methodsCalls.ToArray(), environment);
        }

        private async Task<TestPerson> InvokeBuilder(IEnumerable<MethodCall> methodCalls, IContainerEnvironment environment)
        {
            TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();
            foreach (MethodCall methodCall in methodCalls)
            {
                MethodInfo method = builder.GetType().GetMethods().Single(x => x.ToString()!.Hash() == methodCall.MethodId);

                object?[] arguments = BuildArguments(methodCall.Parameters, method.GetParameters());
                method.Invoke(builder, arguments);
            }
            return await builder.Build(environment);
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