using System.Diagnostics;

namespace Star.CrossDomainTest.CodeGenerator.Domain
{
    [DebuggerDisplay("{RelativePath}")]
    public class GeneratedCode
    {
        public GeneratedCode(string relativePath, string code)
        {
            RelativePath = relativePath;
            Code = code;
        }

        public string RelativePath { get; }
        public string Code { get; }
    }
}
