using System.ComponentModel;
using System.Reflection;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public static class BuilderMethodExtractor
    {
        public static IEnumerable<Method> Extract(Type builderType)
        {
            MethodInfo[] methods = GetMethods(builderType);

            foreach (MethodInfo method in methods)
            {
                var parameters = method.GetParameters()
                    .Select(MapParameter).ToArray();

                string comment = ResolveComment(method);

                yield return new Method(method.Name, method.ToString()!, comment, parameters);
            }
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
