using Star.CrossDomainTest.Infrastructure.Reporting;
using System.Reflection;
using System.Xml.Linq;

namespace Star.CrossDomainTest.Tests;

internal class ReportingTest
{
    [Test]
    public void TrxParserTest()
    {
        string resourceName = "Star.CrossDomainTest.Tests.Ressources.testResults.trx";
        var asm = Assembly.GetExecutingAssembly();

        using (var stream = asm.GetManifestResourceStream(resourceName))
        {
            XDocument xDoc = XDocument.Load(stream);
            var result = TrxParser.ExtractResult(xDoc);
            Assert.That(result.GetPassed().Count(), Is.EqualTo(2));
            Assert.That(result.GetIgnored().Count(), Is.EqualTo(2));
            Assert.That(result.GetFailed().Count(), Is.EqualTo(21));

            var prettyPrint = result.PrettyPrintAsMarkDown();
        }
    }
}