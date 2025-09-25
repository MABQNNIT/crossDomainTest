using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.BuilderInvocation;
using Star.CrossDomainTest.Common.DataAccess;
using Star.CrossDomainTest.Common.Features.BatchJobs;
using Star.CrossDomainTest.Common.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Attributes;
using Star.CrossDomainTest.Teleporter.Export;
using Star.CrossDomainTest.TestDataBuilder;
using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.Foundation.CodeLists;
using Star.Foundation.WebApiCore.TestSuite.Attributes;
using System.Threading;

namespace Star.CrossDomainTest.Tests.TestDataBuilder;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class TestDataBuilderTest
{
    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    [Category("Miljoesikring")]
    public async Task TestDataBuilder_CreateEmptyPerson_ExpectSyntheticPersonInsertedInStarToolsDb()
    {
        IServiceProvider serviceProvider = BuildServiceProvider();
        IBuilderInvoker builderInvoker = serviceProvider.GetRequiredService<IBuilderInvoker>();

        var syntheticPersonProvider = serviceProvider.GetRequiredService<ISyntheticPersonProvider>();
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateFull();
        var environment = await environmentBuilder.StartEnvironment(x => Task.CompletedTask);

        DateTime expiryDateTime = DateTime.Now.AddDays(1);
        ISecurityContext securityContext = BuildSecurityContext();

        DateTime startTime = DateTime.Now;
        var testPerson = await builderInvoker.Invoke(Enumerable.Empty<BuilderInstruction>(), environment, expiryDateTime, securityContext, CancellationToken.None);
        DateTime endTime = DateTime.Now;

        var syntheticPerson = await syntheticPersonProvider.GetPerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);

        syntheticPerson.Should().NotBeNull();
        syntheticPerson!.ExpiryDateTime.Should().Be(expiryDateTime);
        syntheticPerson.CreatedBy.Should().BeEquivalentTo(securityContext);
        syntheticPerson.CreatedDateTime.Should().BeBetween(startTime, endTime);
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestDataBuilder_CreateEmptyPersonAndDeleteAgain_ExpectSyntheticPersonToBeRemovedFromStarToolsDb()
    {
        IServiceProvider serviceProvider = BuildServiceProvider();
        IBuilderInvoker builderInvoker = serviceProvider.GetRequiredService<IBuilderInvoker>();

        var syntheticPersonProvider = serviceProvider.GetRequiredService<ISyntheticPersonProvider>();
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateFull();
        var environment = await environmentBuilder.StartEnvironment(x => Task.CompletedTask);

        DateTime expiryDateTime = DateTime.Now.AddDays(1);
        ISecurityContext securityContext = BuildSecurityContext();

        var testPerson = await builderInvoker.Invoke(Enumerable.Empty<BuilderInstruction>(), environment, expiryDateTime, securityContext, CancellationToken.None);

        var syntheticPerson = await syntheticPersonProvider.GetPerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);
        syntheticPerson.Should().NotBeNull();

        var storage = serviceProvider.GetRequiredService<ISyntheticPersonStorage>();
        await storage.DeletePerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);

        var syntheticPersonAfterDelete = await syntheticPersonProvider.GetPerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);
        syntheticPersonAfterDelete.Should().BeNull();
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task Test()
    {
        IServiceProvider serviceProvider = BuildServiceProvider();
        IBuilderInvoker builderInvoker = serviceProvider.GetRequiredService<IBuilderInvoker>();

        var syntheticPersonProvider = serviceProvider.GetRequiredService<ISyntheticPersonProvider>();
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateFull();
        var environment = await environmentBuilder.StartEnvironment(x => Task.CompletedTask);

        DateTime expiryDateTime = DateTime.Now.AddDays(1);
        ISecurityContext securityContext = BuildSecurityContext();

        var builderInstructions = JsonSerializer.Deserialize<List<BuilderInstruction>>(@"[{""Application"":null,""MethodName"":""WithJobCenter"",""MethodId"":""d209936093f6c11c57334fa79a0f4e56"",""Parameters"":[{""Name"":""jobCenter"",""Value"":""10100""}]},{""Application"":null,""MethodName"":""WithMunicipality"",""MethodId"":""182a332b536ac9e8a23d271a4ad26299"",""Parameters"":[{""Name"":""municipality"",""Value"":""101""}]},{""Application"":null,""MethodName"":""WithPersonName"",""MethodId"":""e872ac407a25edaa38cd5f5f9d1f7af8"",""Parameters"":[{""Name"":""givenName"",""Value"":""Dina""},{""Name"":""middleName"",""Value"":null},{""Name"":""surname"",""Value"":""DagpengemodtagerMedForsoeg""}]},{""Application"":null,""MethodName"":""WithPersonAddress"",""MethodId"":""e24d3b5ea31e96769f544be6c87b72cb"",""Parameters"":[{""Name"":""coName"",""Value"":""C/O""},{""Name"":""mailDeliverySublocationIdentifier"",""Value"":""Rundet\u00E5rn""},{""Name"":""streetName"",""Value"":""K\u00F8bmagergade""},{""Name"":""streetNameAbbreviated"",""Value"":""G\u00E5gade""},{""Name"":""streetBuildingIdentifier"",""Value"":""52A""},{""Name"":""floorIdentifier"",""Value"":""ST""},{""Name"":""suiteIdentifier"",""Value"":""th""},{""Name"":""districtSubdivisionIdentifier"",""Value"":""Hovedstaden""},{""Name"":""postOfficeBoxIdentifier"",""Value"":""9999""},{""Name"":""postCodeIdentifier"",""Value"":""1150""},{""Name"":""districtName"",""Value"":""K\u00F8benhavn K""},{""Name"":""municipalityCode"",""Value"":""101""},{""Name"":""protectedStartDate"",""Value"":null},{""Name"":""protectedEndDate"",""Value"":null},{""Name"":""latitude"",""Value"":null},{""Name"":""longitude"",""Value"":null}]},{""Application"":null,""MethodName"":""WithContactGroup"",""MethodId"":""104d8f01cb56db67bd31c6bcad8ed800"",""Parameters"":[{""Name"":""contactGroup"",""Value"":""Dagpengemodtager""},{""Name"":""startDate"",""Value"":""2025-08-26T00:00:00.0000000\u002B02:00""},{""Name"":""endDate"",""Value"":null}]},{""Application"":null,""MethodName"":""WithUnemploymentFund"",""MethodId"":""a0779c92515f271cfa056f753d1d5e2a"",""Parameters"":[{""Name"":""unemploymentFund"",""Value"":""42""}]},{""Application"":28,""MethodName"":""WithAbsence"",""MethodId"":""cab11b1aa6308ac8623560956a3ec6ad"",""Parameters"":[{""Name"":""startDate"",""Value"":""2025-08-26T00:00:00.0000000\u002B02:00""},{""Name"":""endDate"",""Value"":""2025-10-25T00:00:00.0000000\u002B02:00""},{""Name"":""identifier"",""Value"":""5a23713b-e6a9-4d00-8398-cc860f7bd480""},{""Name"":""absenceType"",""Value"":""KontaktforloebErHosAKassen""},{""Name"":""notificationDate"",""Value"":null},{""Name"":""active"",""Value"":""True""},{""Name"":""nemRefusionIdentifier"",""Value"":null},{""Name"":""cvrNumberIdentifier"",""Value"":null},{""Name"":""productionUnitIdentifier"",""Value"":null},{""Name"":""absenceCauseType"",""Value"":null},{""Name"":""processedStartDate"",""Value"":""False""},{""Name"":""processedEndDate"",""Value"":""False""}]},{""Application"":32,""MethodName"":""WithAbsence"",""MethodId"":""64bbcfe9d733f8322601d7a52213f0c7"",""Parameters"":[{""Name"":""absenceType"",""Value"":""AktiveringJobrotation""}]},{""Application"":32,""MethodName"":""WithAsylumTransition"",""MethodId"":""bbb755b59e0f1c3ac36b500182f28daa"",""Parameters"":[{""Name"":""asylumDate"",""Value"":""2025-09-25T16:34:04.5647436\u002B02:00""},{""Name"":""municipality"",""Value"":""101""},{""Name"":""correctionComment"",""Value"":null},{""Name"":""earlyDate"",""Value"":null},{""Name"":""earlyIntegrationDate"",""Value"":null}]}]");
        //var builderInstructions = JsonSerializer.Deserialize<List<BuilderInstruction>>(@"[{""Application"":null,""MethodName"":""WithJobCenter"",""MethodId"":""d209936093f6c11c57334fa79a0f4e56"",""Parameters"":[{""Name"":""jobCenter"",""Value"":""10100""}]},{""Application"":null,""MethodName"":""WithMunicipality"",""MethodId"":""182a332b536ac9e8a23d271a4ad26299"",""Parameters"":[{""Name"":""municipality"",""Value"":""101""}]},{""Application"":null,""MethodName"":""WithPersonName"",""MethodId"":""e872ac407a25edaa38cd5f5f9d1f7af8"",""Parameters"":[{""Name"":""givenName"",""Value"":""Dennis""},{""Name"":""middleName"",""Value"":null},{""Name"":""surname"",""Value"":""Dagpenge""}]},{""Application"":null,""MethodName"":""WithPersonAddress"",""MethodId"":""e24d3b5ea31e96769f544be6c87b72cb"",""Parameters"":[{""Name"":""coName"",""Value"":""C/O""},{""Name"":""mailDeliverySublocationIdentifier"",""Value"":""Rundet\u00E5rn""},{""Name"":""streetName"",""Value"":""K\u00F8bmagergade""},{""Name"":""streetNameAbbreviated"",""Value"":""G\u00E5gade""},{""Name"":""streetBuildingIdentifier"",""Value"":""52A""},{""Name"":""floorIdentifier"",""Value"":""ST""},{""Name"":""suiteIdentifier"",""Value"":""th""},{""Name"":""districtSubdivisionIdentifier"",""Value"":""Hovedstaden""},{""Name"":""postOfficeBoxIdentifier"",""Value"":""9999""},{""Name"":""postCodeIdentifier"",""Value"":""1150""},{""Name"":""districtName"",""Value"":""K\u00F8benhavn K""},{""Name"":""municipalityCode"",""Value"":""101""},{""Name"":""protectedStartDate"",""Value"":null},{""Name"":""protectedEndDate"",""Value"":null},{""Name"":""latitude"",""Value"":null},{""Name"":""longitude"",""Value"":null}]},{""Application"":null,""MethodName"":""WithContactGroup"",""MethodId"":""104d8f01cb56db67bd31c6bcad8ed800"",""Parameters"":[{""Name"":""contactGroup"",""Value"":""Dagpengemodtager""},{""Name"":""startDate"",""Value"":""8/26/2025 12:00:00 AM""},{""Name"":""endDate"",""Value"":null}]},{""Application"":null,""MethodName"":""WithUnemploymentFund"",""MethodId"":""2576d70d71721f06fa2e67b0735b75dd"",""Parameters"":[{""Name"":""unemploymentFund"",""Value"":""15""},{""Name"":""startDate"",""Value"":""9/15/2025 2:11:37 PM""},{""Name"":""endDate"",""Value"":null}]},{""Application"":32,""MethodName"":""WithAbsence"",""MethodId"":""64bbcfe9d733f8322601d7a52213f0c7"",""Parameters"":[{""Name"":""absenceType"",""Value"":""AktiveringJobrotation""}]},{""Application"":32,""MethodName"":""WithAsylumTransition"",""MethodId"":""bbb755b59e0f1c3ac36b500182f28daa"",""Parameters"":[{""Name"":""asylumDate"",""Value"":""9/25/2025 2:12:08 PM""},{""Name"":""municipality"",""Value"":""101""},{""Name"":""correctionComment"",""Value"":null},{""Name"":""earlyDate"",""Value"":null},{""Name"":""earlyIntegrationDate"",""Value"":null}]}]");
        var testPerson = await builderInvoker.Invoke(builderInstructions!, environment, expiryDateTime, securityContext, CancellationToken.None);

        var syntheticPerson = await syntheticPersonProvider.GetPerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);
        syntheticPerson.Should().NotBeNull();
        syntheticPerson!.BuilderInstructions.Should().BeEquivalentTo(builderInstructions);
        var storage = serviceProvider.GetRequiredService<ISyntheticPersonStorage>();
        await storage.DeletePerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);

        var syntheticPersonAfterDelete = await syntheticPersonProvider.GetPerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);
        syntheticPersonAfterDelete.Should().BeNull();
    }

    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task Test2()
    {
        IServiceProvider serviceProvider = BuildServiceProvider();
        IBuilderInvoker builderInvoker = serviceProvider.GetRequiredService<IBuilderInvoker>();

        var syntheticPersonProvider = serviceProvider.GetRequiredService<ISyntheticPersonProvider>();
        IContainerEnvironmentBuilder environmentBuilder = ContainerEnvironmentBuilderFactory.CreateFull();
        var environment = await environmentBuilder.StartEnvironment(x => Task.CompletedTask);

        //CrossDomainTestPersonBuilder.Create()
        //    .D

        DateTime expiryDateTime = DateTime.Now.AddDays(1);
        ISecurityContext securityContext = BuildSecurityContext();

        var builderInstructions = JsonSerializer.Deserialize<List<BuilderInstruction>>(@"[{""Application"":null,""MethodName"":""WithJobCenter"",""MethodId"":""d209936093f6c11c57334fa79a0f4e56"",""Parameters"":[{""Name"":""jobCenter"",""Value"":""10100""}]},{""Application"":null,""MethodName"":""WithMunicipality"",""MethodId"":""182a332b536ac9e8a23d271a4ad26299"",""Parameters"":[{""Name"":""municipality"",""Value"":""101""}]},{""Application"":null,""MethodName"":""WithPersonName"",""MethodId"":""e872ac407a25edaa38cd5f5f9d1f7af8"",""Parameters"":[{""Name"":""givenName"",""Value"":""S\u00F8ren""},{""Name"":""middleName"",""Value"":null},{""Name"":""surname"",""Value"":""Sygedagpengemodtager""}]},{""Application"":null,""MethodName"":""WithPersonAddress"",""MethodId"":""e24d3b5ea31e96769f544be6c87b72cb"",""Parameters"":[{""Name"":""coName"",""Value"":""C/O""},{""Name"":""mailDeliverySublocationIdentifier"",""Value"":""Rundet\u00E5rn""},{""Name"":""streetName"",""Value"":""K\u00F8bmagergade""},{""Name"":""streetNameAbbreviated"",""Value"":""G\u00E5gade""},{""Name"":""streetBuildingIdentifier"",""Value"":""52A""},{""Name"":""floorIdentifier"",""Value"":""ST""},{""Name"":""suiteIdentifier"",""Value"":""th""},{""Name"":""districtSubdivisionIdentifier"",""Value"":""Hovedstaden""},{""Name"":""postOfficeBoxIdentifier"",""Value"":""9999""},{""Name"":""postCodeIdentifier"",""Value"":""1150""},{""Name"":""districtName"",""Value"":""K\u00F8benhavn K""},{""Name"":""municipalityCode"",""Value"":""101""},{""Name"":""protectedStartDate"",""Value"":null},{""Name"":""protectedEndDate"",""Value"":null},{""Name"":""latitude"",""Value"":null},{""Name"":""longitude"",""Value"":null}]},{""Application"":null,""MethodName"":""WithContactGroup"",""MethodId"":""104d8f01cb56db67bd31c6bcad8ed800"",""Parameters"":[{""Name"":""contactGroup"",""Value"":""SygedagpengemodtagerFraBeskaeftigelse""},{""Name"":""startDate"",""Value"":""8/26/2025 12:00:00 AM""},{""Name"":""endDate"",""Value"":null}]},{""Application"":28,""MethodName"":""WithAbsence"",""MethodId"":""cab11b1aa6308ac8623560956a3ec6ad"",""Parameters"":[{""Name"":""startDate"",""Value"":""8/26/2025 12:00:00 AM""},{""Name"":""endDate"",""Value"":""10/5/2025 12:00:00 AM""},{""Name"":""identifier"",""Value"":null},{""Name"":""absenceType"",""Value"":""SygdomSygemelding""},{""Name"":""notificationDate"",""Value"":null},{""Name"":""active"",""Value"":""True""},{""Name"":""nemRefusionIdentifier"",""Value"":null},{""Name"":""cvrNumberIdentifier"",""Value"":null},{""Name"":""productionUnitIdentifier"",""Value"":null},{""Name"":""absenceCauseType"",""Value"":null},{""Name"":""processedStartDate"",""Value"":""False""},{""Name"":""processedEndDate"",""Value"":""False""}]},{""Application"":32,""MethodName"":""WithAbsence"",""MethodId"":""64bbcfe9d733f8322601d7a52213f0c7"",""Parameters"":[{""Name"":""absenceType"",""Value"":""AktiveringJobrotation""}]},{""Application"":32,""MethodName"":""WithAsylumTransition"",""MethodId"":""bbb755b59e0f1c3ac36b500182f28daa"",""Parameters"":[{""Name"":""asylumDate"",""Value"":""9/25/2025 11:27:08 AM""},{""Name"":""municipality"",""Value"":""101""},{""Name"":""correctionComment"",""Value"":null},{""Name"":""earlyDate"",""Value"":null},{""Name"":""earlyIntegrationDate"",""Value"":null}]}]");
        //var builderInstructions = JsonSerializer.Deserialize<List<BuilderInstruction>>(@"[{""Application"":null,""MethodName"":""WithJobCenter"",""MethodId"":""d209936093f6c11c57334fa79a0f4e56"",""Parameters"":[{""Name"":""jobCenter"",""Value"":""10100""}]},{""Application"":null,""MethodName"":""WithMunicipality"",""MethodId"":""182a332b536ac9e8a23d271a4ad26299"",""Parameters"":[{""Name"":""municipality"",""Value"":""101""}]},{""Application"":null,""MethodName"":""WithPersonName"",""MethodId"":""e872ac407a25edaa38cd5f5f9d1f7af8"",""Parameters"":[{""Name"":""givenName"",""Value"":""Dennis""},{""Name"":""middleName"",""Value"":null},{""Name"":""surname"",""Value"":""Dagpenge""}]},{""Application"":null,""MethodName"":""WithPersonAddress"",""MethodId"":""e24d3b5ea31e96769f544be6c87b72cb"",""Parameters"":[{""Name"":""coName"",""Value"":""C/O""},{""Name"":""mailDeliverySublocationIdentifier"",""Value"":""Rundet\u00E5rn""},{""Name"":""streetName"",""Value"":""K\u00F8bmagergade""},{""Name"":""streetNameAbbreviated"",""Value"":""G\u00E5gade""},{""Name"":""streetBuildingIdentifier"",""Value"":""52A""},{""Name"":""floorIdentifier"",""Value"":""ST""},{""Name"":""suiteIdentifier"",""Value"":""th""},{""Name"":""districtSubdivisionIdentifier"",""Value"":""Hovedstaden""},{""Name"":""postOfficeBoxIdentifier"",""Value"":""9999""},{""Name"":""postCodeIdentifier"",""Value"":""1150""},{""Name"":""districtName"",""Value"":""K\u00F8benhavn K""},{""Name"":""municipalityCode"",""Value"":""101""},{""Name"":""protectedStartDate"",""Value"":null},{""Name"":""protectedEndDate"",""Value"":null},{""Name"":""latitude"",""Value"":null},{""Name"":""longitude"",""Value"":null}]},{""Application"":null,""MethodName"":""WithContactGroup"",""MethodId"":""104d8f01cb56db67bd31c6bcad8ed800"",""Parameters"":[{""Name"":""contactGroup"",""Value"":""Dagpengemodtager""},{""Name"":""startDate"",""Value"":""8/26/2025 12:00:00 AM""},{""Name"":""endDate"",""Value"":null}]},{""Application"":null,""MethodName"":""WithUnemploymentFund"",""MethodId"":""2576d70d71721f06fa2e67b0735b75dd"",""Parameters"":[{""Name"":""unemploymentFund"",""Value"":""15""},{""Name"":""startDate"",""Value"":""9/15/2025 2:11:37 PM""},{""Name"":""endDate"",""Value"":null}]},{""Application"":32,""MethodName"":""WithAbsence"",""MethodId"":""64bbcfe9d733f8322601d7a52213f0c7"",""Parameters"":[{""Name"":""absenceType"",""Value"":""AktiveringJobrotation""}]},{""Application"":32,""MethodName"":""WithAsylumTransition"",""MethodId"":""bbb755b59e0f1c3ac36b500182f28daa"",""Parameters"":[{""Name"":""asylumDate"",""Value"":""9/25/2025 2:12:08 PM""},{""Name"":""municipality"",""Value"":""101""},{""Name"":""correctionComment"",""Value"":null},{""Name"":""earlyDate"",""Value"":null},{""Name"":""earlyIntegrationDate"",""Value"":null}]}]");
        var testPerson = await builderInvoker.Invoke(builderInstructions!, environment, expiryDateTime, securityContext, CancellationToken.None);

        var syntheticPerson = await syntheticPersonProvider.GetPerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);
        syntheticPerson.Should().NotBeNull();
        syntheticPerson!.BuilderInstructions.Should().BeEquivalentTo(builderInstructions);
        var storage = serviceProvider.GetRequiredService<ISyntheticPersonStorage>();
        await storage.DeletePerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);

        var syntheticPersonAfterDelete = await syntheticPersonProvider.GetPerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);
        syntheticPersonAfterDelete.Should().BeNull();
    }


    [Test, Owner(Team.Plan)]
    [JiraIssue("TODO")]
    public async Task TestDataBuilder_CreateEmptyPersonAndAndRunDeleteBatchJob_ExpectSyntheticPersonToBeRemovedFromAllDatabases()
    {
        ICrossDomainTestPersonBuilder testPersonBuilder = CrossDomainTestPersonBuilder.Create();
        IContainerEnvironmentBuilder containerEnvironmentBuilder = ContainerEnvironmentBuilderFactory.CreateFull();

        await using (TestExecutor executor = await TestExecutor.Create(testPersonBuilder, containerEnvironmentBuilder))
        {
            var provider = executor.ServiceProvider.GetRequiredService<ISyntheticPersonProvider>();

            var syntheticPerson = await provider.GetPerson(executor.TestPerson.CivilRegistrationIdentifier, CancellationToken.None);
            syntheticPerson.Should().NotBeNull();

            //TODO: Hvad gør vi for at afvikle batchjobbet?
            //await executor.InStarTools().RunBatchJob(x => x.DeleteSyntheticPersons);

            var batchJobFeature = executor.ServiceProvider.GetRequiredService<DeleteSyntheticPersonsBatchJobFeature>();
            await batchJobFeature.Execute(CancellationToken.None);
        }
    }


    private static ISecurityContext BuildSecurityContext()
    {
        return new SecurityContextBuilder()
            .WithImpersonatedAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithCallingAuthority(OrganisationTypeCodeList.STAR, StarApplication.DFDG)
            .WithCaller("FullName", "Identifier", null, RequestUserTypeCodeList.System)
            .Build();
    }

    private static IConfiguration GetConfiguration()
    {
        return new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();
    }

    private static IServiceProvider BuildServiceProvider()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddTestDataBuilder();
        services.AddTeleporterExport();
        services.AddTransient(x => GetConfiguration());

        IServiceProvider serviceProvider = services.BuildServiceProvider();
        return serviceProvider;
    }
}
