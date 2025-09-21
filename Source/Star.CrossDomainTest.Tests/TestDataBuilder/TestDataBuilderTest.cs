using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common;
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
        var testPerson = await builderInvoker.Invoke(Enumerable.Empty<BuilderMethodInvocation>(), environment, expiryDateTime, securityContext, CancellationToken.None);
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

        var testPerson = await builderInvoker.Invoke(Enumerable.Empty<BuilderMethodInvocation>(), environment, expiryDateTime, securityContext, CancellationToken.None);

        var syntheticPerson = await syntheticPersonProvider.GetPerson(testPerson.CivilRegistrationIdentifier, CancellationToken.None);
        syntheticPerson.Should().NotBeNull();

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
