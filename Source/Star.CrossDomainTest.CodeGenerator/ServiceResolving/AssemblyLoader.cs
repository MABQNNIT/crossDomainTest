using System.Reflection;
using System.Text.RegularExpressions;

namespace Star.CrossDomainTest.CodeGenerator.ServiceResolving
{
    internal static class AssemblyLoader
    {
        private static readonly Regex _regex = new Regex(@"Star\.(.+?)\.ClientApi\.dll");

        public static IEnumerable<Assembly> Load(string path)
        {
            var files = Directory.GetFiles(path, "*.dll", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                Match match = _regex.Match(Path.GetFileName(file));
                if (match.Success)
                {
                    yield return Assembly.LoadFrom(file);
                }
            }
        }
    }
}