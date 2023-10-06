using Star.CrossDomainTest.Infrastructure.Facades.Lss;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
[Category("UiTest")]
public class LssTest
{
    [Test]
    public async Task TestLss()
    {
        IContainerEnvironmentBuilder environment = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog
            .GetDagpengeModtager(environment)
            .WithCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
            LssTestContext context = await executor.CreateLssContext();
            FrontPage frontPage = await context.GotoFrontPage();
            StatusPage statusPage = await frontPage.SearchPerson();
            CvPage cvPage = await statusPage.VisCv();

            string? cpr = await cvPage.GetTextByHeading("CPR-nr.");
            string? name = await cvPage.GetTextByHeading("Navn");

            Assert.AreEqual(executor.TestPerson.CivilRegistrationIdentifier, cpr);
            Assert.AreEqual("Entesar Vicento Friis-Scheel", name);
        }
    }

    [Test, Ignore("This is only a temp setup test")]
    public async Task TestLssForSit()
    {
        IContainerEnvironmentBuilder environment = ContainerEnvironmentBuilderFactory.Create()
            .WithLssForSit()
            .Build();

        TestPersonBuilder builder = TestPersonBuilder.NoTestPerson();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environment))
        {
        }
    }

    private static IContainerEnvironmentBuilder GetEnvironment()
    {
        return ContainerEnvironmentBuilderFactory.Create()
            .WithRabbitMq()
            .WithProfileData()
            .WithStagingDwh()
            .WithMockServerDfdg(scriptSubFolder: "Simple1")
            .WithMockServerJobnet(scriptSubFolder: "Simple1")
            .WithMockServerLegacy(scriptSubFolder: "Simple1")
            .WithJobSearchDb().WithJobSearchWebApi()
            .WithBorgerkommunikationDb().WithBorgerkommunikationWebApi()
            .WithBorgerindsatsDb().WithBorgerindsatsWebApi()
            .WithEksterneDataDb().WithEksterneDataWebApi()
            .WithVisiteringOgStatusDb().WithVisiteringOgStatusWebApi()
            .WithKontaktforloebDb().WithKontaktforloebWebApi()
            .WithVirksomhedsIndsatsDb().WithVirksomhedsIndsatsWebApi()
            .WithYdelsesudstillingDb().WithYdelsesudstillingWebApi()
            .WithLss()
            .Build();
    }
}