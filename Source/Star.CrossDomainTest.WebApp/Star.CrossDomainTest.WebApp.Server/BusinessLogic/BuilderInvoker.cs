using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.WebApp.Shared;
using System.ComponentModel;
using System.Reflection;

namespace Star.CrossDomainTest.WebApp.Server.BusinessLogic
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

                object[] arguments = BuildArguments(methodCall.Parameters, method.GetParameters());
                method.Invoke(builder, arguments);
            }

            await builder.Build();
        }

        private object[] BuildArguments(IEnumerable<ParameterValue> parameters, ParameterInfo[] parameterInfos)
        {
            List<object> arguments = new List<object>();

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
                    object value = typeConverter.ConvertFromString(parameter.Value);
                    arguments.Add(value);
                }
            }

            return arguments.ToArray();
        }

        private IEnumerable<MethodCall> ExtractMethods(List<Dictionary<string, string?>> data)
        {
            foreach (var item in data)
            {
                string methodName = item["__methodName"]!;
                string methodId = item["__methodId"]!;

                var arguments = item
                    .Where(x => !x.Key.StartsWith("__"))
                    .Select(x => new ParameterValue(x.Key, x.Value))
                    .ToArray();

                yield return new MethodCall(methodName, methodId, arguments);
            }
        }
    }
}
