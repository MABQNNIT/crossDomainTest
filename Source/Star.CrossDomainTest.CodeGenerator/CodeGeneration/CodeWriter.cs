using Star.CrossDomainTest.CodeGenerator.Domain;
using System.Text;

namespace Star.CrossDomainTest.CodeGenerator.CodeGeneration
{
    internal static class CodeWriter
    {
        public static void RemoveExistingGeneratedCode(string basePath)
        {
            string[] files = Directory.GetFiles(basePath, "*.cs", SearchOption.AllDirectories);
            foreach (var file in files)
            {
                //WireMock contains content which should not be deleted during code generation
                if (file.EndsWith(".g.cs") && !file.Contains("WireMock"))
                {
                    File.Delete(file);
                }
            }
        }

        public static void WriteCode(string basePath, IEnumerable<GeneratedCode> generatedCodeFiles)
        {
            foreach (GeneratedCode generatedCode in generatedCodeFiles)
            {
                string filePath = Path.Combine(basePath, generatedCode.RelativePath);

                EnsureDirectoryExists(filePath);

                File.WriteAllText(filePath, generatedCode.Code, Encoding.UTF8);
            }
        }

        private static void EnsureDirectoryExists(string filePath)
        {
            string directoryPath = Path.GetDirectoryName(filePath)!;
            Directory.CreateDirectory(directoryPath);
        }
    }
}
