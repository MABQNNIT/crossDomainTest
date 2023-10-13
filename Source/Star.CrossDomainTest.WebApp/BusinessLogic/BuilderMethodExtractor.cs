using System.ComponentModel;
using System.Reflection;
using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    internal static class BuilderMethodExtractor
    {
        public static IEnumerable<BuilderMethod> Extract(Type builderType)
        {
            MethodInfo[] methods = GetMethods(builderType);

            foreach (MethodInfo method in methods)
            {
                var parameters = method.GetParameters()
                    .Select(MapParameter).ToArray();

                string comment = ResolveComment(method);

                IEnumerable<BuilderMethod> subMethods = GetSubMethods(method);

                yield return new BuilderMethod(method.Name, method.ToString()!, comment, parameters, subMethods);
            }
        }

        private static IEnumerable<BuilderMethod> GetSubMethods(MethodInfo method)
        {
            var parameters = method.GetParameters();
            foreach (var parameter in parameters)
            {
                if (parameter.ParameterType.IsGenericType && parameter.ParameterType.GetGenericTypeDefinition() == typeof(Action<>))
                {
                    return Extract(parameter.ParameterType.GetGenericArguments().Single());
                }
            }

            return Enumerable.Empty<BuilderMethod>();
        }

        private static string ResolveComment(MethodInfo method)
        {
            string? comment = method.GetCustomAttribute<DescriptionAttribute>()?.Description;
            return comment is null ? string.Empty : $"({comment})";
        }

        private static MethodInfo[] GetMethods(Type builderType)
        {
            return builderType
                .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(x => x.Name != "Build")
                .ToArray();
        }

        private static Parameter MapParameter(ParameterInfo x)
        {
            return new Parameter(x.Name!, x.ParameterType, x.DefaultValue);
        }
    }
}
