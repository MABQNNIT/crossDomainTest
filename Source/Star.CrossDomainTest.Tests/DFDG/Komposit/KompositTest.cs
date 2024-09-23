using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.Foundation.WebApiCore.TestSuite.Attributes;

namespace Star.CrossDomainTest.Tests.Komposit;

[Owner(Team.Plan)]
public class KompositTest : ReusableEnvironmentTestBase
{
    [Test]
    [JiraIssue("TODO")]
    public async Task Komposit_GetAllCodeLists_ExpectSuccess()
    {
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
        {
            var result = await executor.InKomposit().AsStar().Call(x => x.CodeLists.V1.GetAllCodeLists());
            result.ReturnValue.Should().HaveCountGreaterThan(1); // Antallet af elementer er ikke vigtigt for denne test
        }
    }

    [Test]
    [JiraIssue("TODO")]
    public async Task Komposit_GetAllErrorCodes_ExpectSuccess()
    {
        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.CreateFromExistingEnvironment(builder, Environment))
        {
            var result = await executor.InKomposit().AsStar().Call(x => x.CodeLists.V1.GetAllErrorCodeList());
            result.ReturnValue.Should().HaveCountGreaterThan(1); // Antallet af elementer er ikke vigtigt for denne test
        }
    }

    protected override IContainerEnvironmentBuilder GetEnvironmentBuilder()
    {
        return ContainerEnvironmentBuilderFactory.Create()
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