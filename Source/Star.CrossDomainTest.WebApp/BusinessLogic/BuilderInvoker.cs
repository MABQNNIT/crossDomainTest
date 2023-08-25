using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.WebApp.DomainModel;
using Star.CrossDomainTest.WebApp.Helpers;
using System.ComponentModel;
using System.Reflection;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public class BuilderInvoker : IBuilderInvoker
    {
        public async Task<TestPerson> Invoke(IEnumerable<MethodCall> methodsCalls, IContainerEnvironmentBuilder environment)
        {
            return await InvokeBuilder(methodsCalls.ToArray(), environment);
        }

        private async Task<TestPerson> InvokeBuilder(IEnumerable<MethodCall> methodCalls, IContainerEnvironmentBuilder environment)
        {
            TestPersonBuilder builder = TestPersonBuilder.Create(environment);
            foreach (MethodCall methodCall in methodCalls)
            {
                MethodInfo method = GetMethodInfo(builder, methodCall);
                object?[] arguments = BuildArguments(methodCall, method);
                method.Invoke(builder, arguments);
            }
            return await builder.Build(environment);
        }

        private static MethodInfo GetMethodInfo(TestPersonBuilder builder, MethodCall methodCall)
        {
            return builder.GetType().GetMethods().Single(x => x.ToString()!.Hash() == methodCall.MethodId);
        }

        private object?[] BuildArguments(MethodCall methodCall, MethodInfo methodInfo)
        {
            List<object?> arguments = new List<object?>();

            foreach (ParameterNameAndValue parameter in methodCall.Parameters)
            {
                Type parameterType = methodInfo.GetParameters().Single(x => x.Name == parameter.Name).ParameterType;

                if (parameter.Value == null)
                {
                    arguments.Add(null);
                }
                else if (parameter.Name == "creatorAction")
                {
                    List<Delegate> subActions = new List<Delegate>();
                    foreach (var subMethodCall in methodCall.SubMethodCalls)
                    {
                        Type subBuilderType = parameterType.GetGenericArguments().Single();
                        MethodInfo subBuilderMethod = subBuilderType.GetMethod(subMethodCall.Method);
                        ParameterValueAndType[] parameters = GetParameters(subMethodCall, subBuilderMethod);

                        Delegate subAction = DelegateBuilder.BuildDelegate(parameterType, subBuilderMethod, parameters);
                        subActions.Add(subAction);
                    }

                    var action = Delegate.Combine(subActions.ToArray());
                    arguments.Add(action);
                }
                else
                {
                    object? value = BuildValue(parameter.Value, parameterType);
                    arguments.Add(value);
                }
            }

            return arguments.ToArray();
        }

        private static object? BuildValue(string? value, Type parameterType)
        {
            if (value == null)
            {
                return null;
            }

            TypeConverter typeConverter = TypeDescriptor.GetConverter(parameterType);
            return typeConverter.ConvertFromString(value);
        }

        private static ParameterValueAndType[] GetParameters(MethodCall subMethodCall, MethodInfo methodInfo1)
        {
            ParameterInfo[] parameters = methodInfo1.GetParameters();

            return subMethodCall.Parameters
                .Select(x => BuildParameterValueAndType(x, parameters.Single(y => y.Name == x.Name)))
                .ToArray();
        }

        private static ParameterValueAndType BuildParameterValueAndType(ParameterNameAndValue parameterValue, ParameterInfo parameterInfo)
        {
            object? value = BuildValue(parameterValue.Value, parameterInfo.ParameterType);
            return new ParameterValueAndType(value, parameterInfo.ParameterType);
        }
    }
}
