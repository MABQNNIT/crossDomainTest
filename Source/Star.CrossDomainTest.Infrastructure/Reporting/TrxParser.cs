using System.Xml.Linq;

namespace Star.CrossDomainTest.Infrastructure.Reporting;

public static class TrxParser
{
    public static TrxParseResult ExtractResult(XDocument trxDocument)
    {
        XNamespace ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";

        // 1) Byg opslagstabel: testId -> OwningTeam fra TestDefinitions
        var ownerByTestId = trxDocument
            .Descendants(ns + "TestDefinitions")
            .Elements(ns + "UnitTest")
            .Select(u => new
            {
                Id = (string)u.Attribute("id"),
                Owner = (string)u
                    .Element(ns + "Owners")?
                    .Element(ns + "Owner")?
                    .Attribute("name")
            })
            .Where(x => !string.IsNullOrEmpty(x.Id))
            .ToDictionary(x => x.Id, x => x.Owner ?? string.Empty);

        // 2) Parse alle UnitTestResult til TrxUnitTestResult
        var results = trxDocument
            .Descendants(ns + "UnitTestResult")
            .Select(r =>
            {
                var testId = (string)r.Attribute("testId");
                var testName = (string)r.Attribute("testName");
                var status = (string)r.Attribute("outcome");

                // Fejlbesked, hvis der findes en
                var message = r
                                  .Element(ns + "Output")?
                                  .Element(ns + "ErrorInfo")?
                                  .Element(ns + "Message")?
                                  .Value
                              ?? string.Empty;

                // Hent team-navn fra definitions-lookup
                ownerByTestId.TryGetValue(testId, out var owningTeam);

                return new TrxUnitTestResult(
                    TestName: testName,
                    OwningTeam: owningTeam ?? string.Empty,
                    Message: message,
                    Status: Enum.Parse<TrxResultStatus>(status!)
                );
            })
            .ToList();

        return new TrxParseResult(results);
    }
}