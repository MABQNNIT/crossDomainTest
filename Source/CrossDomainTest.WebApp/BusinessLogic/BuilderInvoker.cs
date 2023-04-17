using CrossDomainTest.WebApp.Models;
using CrossDomainTest.WebApp.Pages;
using Star.CrossDomainTest.Infrastructure.Helpers;
using System.ComponentModel;
using System.Reflection;

namespace CrossDomainTest.WebApp.BusinessLogic
{
    public class BuilderInvoker
    {
        public async Task Invoke(List<Dictionary<string, string?>> payload)
        {
            IEnumerable<MethodCall> methods = ExtractMethods(payload!).ToArray();

            await InvokeBuilder(methods.ToArray());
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
