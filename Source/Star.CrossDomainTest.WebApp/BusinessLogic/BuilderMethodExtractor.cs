using System.Reflection;
using System.Xml;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public static class BuilderMethodExtractor
    {
        public static IEnumerable<Method> Extract(Type builderType)
        {
            string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, "Star.CrossDomainTest.Infrastructure.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            MethodInfo[] methods = GetMethods(builderType);

            foreach (MethodInfo method in methods)
            {
                var parameters = method.GetParameters()
                    .Select(MapParameter).ToArray();

                string? comment = ResolveComment(doc, method);

                yield return new Method(method.Name, method.ToString()!, comment, parameters);
            }
        }

        private static string? ResolveComment(XmlDocument doc, MethodInfo method)
        {
            foreach (XmlElement element in doc.GetElementsByTagName("member"))
            {
                string lookup = $".{method.Name}(";
                if (element.GetAttribute("name").Contains(lookup))
                {
                    return element.FirstChild?.InnerText.Trim();
                }
            }

            return null;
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
