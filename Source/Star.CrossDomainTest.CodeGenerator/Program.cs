using Star.CrossDomainTest.CodeGenerator.CodeGeneration;
using Star.CrossDomainTest.CodeGenerator.Common;
using Star.CrossDomainTest.CodeGenerator.Domain;
using Star.CrossDomainTest.CodeGenerator.ServiceResolving;
using System.Reflection;

namespace Star.CrossDomainTest.CodeGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string location = Assembly.GetExecutingAssembly().Location;
            DirectoryInfo root = new FileInfo(location).Directory!.FindAncestor("Source");

            string dllPath = Path.Combine(root.FullName, @"Star.CrossDomainTest.Tests\bin");
            string outputPath = Path.Combine(root.FullName, @"Star.CrossDomainTest.Infrastructure\Facades");

            IEnumerable<Assembly> clientApiAssemblies = AssemblyLoader.Load(dllPath).ToList();

            CodeWriter.RemoveExistingGeneratedCode(outputPath);

            foreach (Assembly assembly in clientApiAssemblies)
            {
                string catalogName = ResolveCatalogName(assembly);
                string clientApiNamespace = ResolveClientApiNamespace(assembly);

                IEnumerable<Service> services = ServiceExtractor.ExtractServices(assembly).ToList();
                IEnumerable<GeneratedCode> code = CodeGeneration.CodeGenerator.Generate(catalogName, clientApiNamespace, services).ToList();

                CodeWriter.WriteCode(outputPath, code);
            }
        }

        private static string ResolveCatalogName(Assembly assembly)
        {
            return string.Join(".", assembly.GetName().Name!.Split('.')[1]);
        }

        private static string ResolveClientApiNamespace(Assembly assembly)
        {
            return assembly.FullName.Split(',')[0];
        }
    }
}