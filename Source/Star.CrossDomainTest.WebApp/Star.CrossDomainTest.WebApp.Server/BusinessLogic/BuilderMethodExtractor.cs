using System.Reflection;

namespace Star.CrossDomainTest.WebApp.Server.BusinessLogic
{
    public static class BuilderMethodExtractor
    {
        public static IEnumerable<Method> Extract(Type builderType)
        {
            MethodInfo[] methods = GetMethods(builderType);

            foreach (var method in methods)
            {
                var parameters = method.GetParameters()
                    .Select(MapParameter).ToArray();

                yield return new Method(method.Name, method.ToString(), parameters);
            }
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
            return new Parameter(x.Name, x.ParameterType, x.DefaultValue);
        }
    }
}
