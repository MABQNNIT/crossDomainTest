using Moq;
using Star.CrossDomainTest.ClientApiGenerator.Tests.TargetDesign;
using Star.CrossDomainTest.ClientApiGenerator.Tests.TargetDesign.GenericBuilder;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Xunit;

namespace Star.CrossDomainTest.ClientApiGenerator.Tests;

public class FacadeWithBuilderTests
{
    /**************************************************************************************
     * Kør denne test i debug mode og se hvordan data ser ud inde i Facaden.
     * Der er sat et Debugger.Break statement ind, så man kan inspicere det korrekte sted
     **************************************************************************************/

    [Fact]
    public async Task CreatePreviousJobExperience_should_accept_multiple_expressions()
    {
        var testPersonMock = new Mock<ITestPerson>();
        var testDataSecurityContextMock = new Mock<ISecurityContext>();
        var serviceProviderMock = new Mock<IServiceProvider>();
        
        var facade = new FacadeWithBuilder(testPersonMock.Object, testDataSecurityContextMock.Object, serviceProviderMock.Object);

        // Default builder.
        await facade.CreatePreviousJobExperience();

        // bruger defineret builder, med et specifikt cprnummer.
        await facade.CreatePreviousJobExperience(b => b.With(_ => _.CivilRegistrationIdentifier = "0123456789"));
        
        // bruger defineret builder, med et ugyldigt cprnummer override.
        await facade.CreatePreviousJobExperience(b=> b.ForKortCpr());

        // bruger defineret builder, med en specifik navngiven configuration, plus en override.
        await facade.CreatePreviousJobExperience(b=> b.HansemannLuchter(), b => b.ForLangtCpr());
    }
}