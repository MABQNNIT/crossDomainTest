using System.Reflection;
using System.Xml.Linq;

namespace Star.CrossDomainTest.CodeGenerator.ServiceResolving
{
    internal static class AssemblyLoader
    {
        public static IEnumerable<Assembly> Load(DirectoryInfo sourceRoot)
        {
            string projectFullPath = @$"{sourceRoot}\Star.CrossDomainTest.Infrastructure\Star.CrossDomainTest.Infrastructure.csproj";

            IEnumerable<PackageReference> packageReferences = ResolveClientApis(projectFullPath);

            string packagesFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), @".nuget\packages");

            foreach (var packageReference in packageReferences)
            {
                string folder = Path.Combine(packagesFolderPath, packageReference.Name.ToLower() + @"\" + packageReference.Version);
                if (!Directory.Exists(folder))
                {
                    throw new Exception($"PackageReference {packageReference.Name}.{packageReference.Version} does not seem to be restored");
                }

                string dllFilePath = Directory.GetFiles(folder, packageReference.Name.ToLower() + ".dll", SearchOption.AllDirectories).Single();

                Assembly assembly = Assembly.LoadFile(dllFilePath);

                yield return assembly;
            }
        }

        private static IEnumerable<PackageReference> ResolveClientApis(string projectPath)
        {
            XDocument doc = XDocument.Load(projectPath);
            return doc.Descendants("PackageReference")
                .Select(x => new PackageReference(x.Attribute("Include")!.Value, x.Attribute("Version")!.Value))
                .Where(x => x.Name.StartsWith("Star.") && x.Name.EndsWith(".ClientApi"))
                .ToList();
        }

        private record PackageReference(string Name, string Version);
    }
}