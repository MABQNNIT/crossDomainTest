using Microsoft.Extensions.DependencyInjection;
using Moq;
using Star.CrossDomainTest.ClientApiGenerator.Tests.TargetDesign;
using Star.CrossDomainTest.ClientApiGenerator.Tests.TargetDesign.GenericBuilder;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Xunit;

namespace Star.CrossDomainTest.ClientApiGenerator.Tests;

public class FacadeWithBuilderTests
{
    [Fact]
    public async Task TestGenericBuilder()
    {
        var testPersonMock = new Mock<ITestPerson>();
        var testDataSecurityContextMock = new Mock<ISecurityContext>();
        var serviceProviderMock = new Mock<IServiceProvider>();
        
        var facade = new FacadeWithBuilder(testPersonMock.Object, testDataSecurityContextMock.Object, serviceProviderMock.Object);
        
        // Default builder.
        await facade.CreatePreviousJobExperience();

        // bruger defineret builder (samme som ovenfor).
        var builder = new GenericBuilder<CreatePreviousJobExperienceInput>()
            .Default();
        await facade.CreatePreviousJobExperience(builder);

        // bruger defineret builder, med et ugyldigt cprnummer.
        builder
            .Default()
            .ForKortCpr();
        await facade.CreatePreviousJobExperience(builder);

        // bruger defineret builder, med en specifik navngiven configuration.
        builder
            .Default()
            .HansemannLuchter();
        await facade.CreatePreviousJobExperience(builder);

    }
}

public class ServiceScopeDummy : IServiceScope
{
    public ServiceScopeDummy(IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }

    public IServiceProvider ServiceProvider { get; }
}