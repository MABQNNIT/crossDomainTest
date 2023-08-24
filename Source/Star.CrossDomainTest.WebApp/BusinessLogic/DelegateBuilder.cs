using System.Linq.Expressions;
using System.Reflection;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public class ParameterValueAndType
    {
        public ParameterValueAndType(object? value, Type type)
        {
            Value = value;
            Type = type;
        }

        public object? Value { get; }
        public Type Type { get; }
    }

    public class DelegateBuilder
    {
        public static Delegate BuildDelegate(Type subBuilderType, MethodInfo method, params ParameterValueAndType[] missingParamValues)
        {
            var queueMissingParams = new Queue<ParameterValueAndType>(missingParamValues);

            var dgtMi = subBuilderType.GetMethod("Invoke");
            var dgtRet = dgtMi.ReturnType;
            var dgtParams = dgtMi.GetParameters();

            var paramsOfDelegate = dgtParams
                .Select(tp => Expression.Parameter(tp.ParameterType, tp.Name))
                .ToArray();

            var methodParams = method.GetParameters();

            if (method.IsStatic)
            {
                var paramsToPass = methodParams
                    .Select((p, i) => CreateParam(paramsOfDelegate, i, p, queueMissingParams))
                    .ToArray();

                var expr = Expression.Lambda(subBuilderType,
                    Expression.Call(method, paramsToPass),
                    paramsOfDelegate);

                return expr.Compile();
            }
            else
            {
                var paramThis = Expression.Convert(paramsOfDelegate[0], method.DeclaringType);

                var paramsToPass = methodParams
                    .Select((p, i) => CreateParam(paramsOfDelegate, i + 1, p, queueMissingParams))
                    .ToArray();

                var expr = Expression.Lambda(subBuilderType,
                    Expression.Call(paramThis, method, paramsToPass),
                    paramsOfDelegate);

                return expr.Compile();
            }
        }

        private static Expression CreateParam(ParameterExpression[] paramsOfDelegate, int i, ParameterInfo callParamType, Queue<ParameterValueAndType> queueMissingParams)
        {
            if (i < paramsOfDelegate.Length)
            {
                return Expression.Convert(paramsOfDelegate[i], callParamType.ParameterType);
            }

            if (queueMissingParams.Count > 0)
            {
                ParameterValueAndType value = queueMissingParams.Dequeue();
                return Expression.Constant(value.Value, value.Type);
            }

            if (callParamType.ParameterType.IsValueType)
            {
                return Expression.Constant(Activator.CreateInstance(callParamType.ParameterType));
            }

            return Expression.Constant(null);
        }
    }
}
