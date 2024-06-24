using System.Text;
using System.Text.RegularExpressions;
using Star.CrossDomainTest.Infrastructure.Helpers;

namespace Star.CrossDomainTest.Tests
{
    public abstract class TestBase
    {
        private string? _compiledPattern;
        private readonly List<string> _allowedTestPatterns =
        [
            @"Star\.CrossDomainTest\.Tests\.Security.*", // All security tests
            @"Star\.CrossDomainTest\.Tests\.FrameworkInternal\.InternalTests.*", // All internal framework tests
            @"Star\.CrossDomainTest\.Tests\.Examples.*", // Demo
        ];

        private string CompiledPattern => _compiledPattern ??= BuildRegex();

        private string BuildRegex()
        {
            var builder = new StringBuilder();
            builder.Append('(');
            
            for (var i = 0; i < _allowedTestPatterns.Count; i++)
            {
                builder.Append(_allowedTestPatterns[i]);
                if (i < _allowedTestPatterns.Count - 1)
                {
                    builder.Append('|');
                }
            }

            builder.Append(')');
            
            return builder.ToString();
        }

        [SetUp]
        public async Task FilterSetup()
        {
            var isAllowed = Regex.IsMatch(
                TestContext.CurrentContext.Test.FullName,
                CompiledPattern,
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            if (isAllowed)
            {
                // Temporary measure
                await CleanupDockerNetworks();
                return;
            }

            Assert.Ignore($"{TestContext.CurrentContext.Test.FullName} is not matched in allowed tests, and is ignored for now.\nTo include, update whitelist in TestBase");
        }

        protected virtual async Task CleanupDockerNetworks()
        {
            await DockerUtil.ClearUnusedNetworks();
        }
    }
}
