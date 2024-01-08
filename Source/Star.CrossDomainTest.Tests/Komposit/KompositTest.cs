namespace Star.CrossDomainTest.Tests.Komposit;

public class KompositTest
{
    [Test]
    public async Task Komposit_GetAllCodeLists_ExpectSuccess()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            await executor.InKomposit().AsStar().Call(x => x.CodeLists.V1.GetAllCodeLists());
        }
    }

    [Test]
    public async Task Komposit_GetAllErrorCodes_ExpectSuccess()
    {
        IContainerEnvironmentBuilder environmentBuilder = GetEnvironment();

        TestPersonBuilder builder = TestPersonBuilder.DataCatalog.GetDagpengeModtager()
            .WithDefaultCv();

        await using (TestExecutor executor = await TestExecutor.Create(builder, environmentBuilder))
        {
            await executor.InKomposit().AsStar().Call(x => x.CodeLists.V1.GetAllErrorCodeList());
        }
    }

    private static IContainerEnvironmentBuilder GetEnvironment()
    {
        return ContainerEnvironmentBuilderFactory.Create()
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
            .WithMatch();
    }
}

