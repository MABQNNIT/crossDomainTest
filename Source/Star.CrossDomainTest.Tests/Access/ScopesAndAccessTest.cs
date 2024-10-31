using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.WebApi;
using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;

namespace Star.CrossDomainTest.Tests.Access;

[TestFixture]
public class ScopesAndAccessTest : ReusableEnvironmentTestBase
{
    [TestCaseSource(typeof(TaxonomyAccessTestSource), nameof(TaxonomyAccessTestSource.TaxonomyTestCases)), Owner(Team.Jobsoegning)]
    public async Task TestAccessAndScopes(ScopesAndAccessTestData data)
    {
        var builder = TestPersonBuilder.NoTestPerson();
        await using TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment);
        
        // Execute test action
        try
        {
            await data.TestAction(executor);
        }
        catch
        {
            // Muting all exceptions
        }

        var correlationIdCollector = (ICorrelationIdCollector)executor.ServiceProvider.GetRequiredService(typeof(ICorrelationIdCollector));
        var latestCorrelationId = correlationIdCollector.GetLatestCorrelationId().ToString();
        var authAccessLogs = (await GetLogs(executor.Environment.AuthAccessEngine.WebApi!, latestCorrelationId));

        var isAuthorized = CheckIsAuthorized(authAccessLogs);
        isAuthorized.Should().Be(data.ShouldHaveAccess, "isAuthorized should match expected. Test case: {0}", data.TestCaseDescription);
    }

    private static bool CheckIsAuthorized(List<EcsLogEntry> authAccessLogs) =>
        !authAccessLogs.Exists(log =>
            log.EcsMessage?.ErrorMessage?.Equals("You are not authorized to execute the operation", StringComparison.OrdinalIgnoreCase)
            ?? false);

    private static async Task<List<EcsLogEntry>> GetLogs(WebApiContainer webApi, string latestCorrelationId)
    {
        var logs = (await webApi.LogReader.ReadLogLines<EcsLogEntry>())
            .Where(logEntry => logEntry.Metadata?.CorrelationId == latestCorrelationId)
            .ToList();

        logs.Should().NotBeNullOrEmpty();
        return logs;
    }

    protected override IContainerEnvironmentBuilder GetEnvironmentBuilder()
    {
        var customizer = new ContainerEnvironmentCustomizations();
        customizer.Add(ContainerEnvironmentName.All, ContainerEnvironmentCustomizers.FormatConsoleLoggingAsJson);
        return ContainerEnvironmentBuilderFactory.Create(customizer)
            .WithMockServerDfdg("Simple1")
            .WithKomposit()
            .WithJobSearch()
            .WithVisiteringOgStatus()
            .WithKontaktforloeb()
            .WithEksternKommunikation()
            .WithBorgerkommunikation()
            .WithEksterneData()
            .WithVirksomhedsindsats()
            .WithYdelsesudstilling()
            .WithBorgerindsats()
            .WithTaxonomy()
            .WithMatch();
    }
}
