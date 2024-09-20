using Star.CrossDomainTest.Infrastructure.Helpers;
using System.Text;
using System.Text.RegularExpressions;

namespace Star.CrossDomainTest.Tests
{
    public abstract class TestBase
    {
        private string? _includedTestsCompiledPattern;
        private readonly List<string> _includedTestsPatterns =
        [
            @"Star\.CrossDomainTest\.Tests\.Security.*", // All security tests
            @"Star\.CrossDomainTest\.Tests\.FrameworkInternal.*", // All internal framework tests
            @"Star\.CrossDomainTest\.Tests\.Examples.*", // Demo
            @"Star\.CrossDomainTest\.Tests\.DFDG\.Borgerindsats.*", // All Borgerindssats tests
            @"Star\.CrossDomainTest\.Tests\.EksterneData\.EventPublishing.*", // All EksterneData EventPublishing tests
            @"Star\.CrossDomainTest\.Tests\.DFDG\.Borgerkommunikation", // All Borgerkommunikation tests
            @"Star\.CrossDomainTest\.Tests\.DFDG\.EksternKommunikation", // All EksternKommunikation tests
            @"Star\.CrossDomainTest\.Tests\.DFDG\.Taxonomy.*", // All Taxonomy tests
            @"Star\.CrossDomainTest\.Tests\.DFDG\.EksterneData.*",
            @"Star\.CrossDomainTest\.Tests\.DFDG\.JobSearch.*",
            @"Star\.CrossDomainTest\.Tests\.Komposit.*",
            "TestJobnetCvOplysninger",
            "TestDitJobmatchJSJS",
            "TestDitJobmatchAnsaettelsesbetingelser",
        ];

        private string IncludedTestsPattern => _includedTestsCompiledPattern ??= BuildRegex();

        private string BuildRegex()
        {
            var builder = new StringBuilder();
            builder.Append('(');

            for (var i = 0; i < _includedTestsPatterns.Count; i++)
            {
                builder.Append(_includedTestsPatterns[i]);
                if (i < _includedTestsPatterns.Count - 1)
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
                IncludedTestsPattern,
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
