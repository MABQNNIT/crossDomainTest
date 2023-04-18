using Xunit;
using Xunit.Abstractions;

namespace Star.CrossDomainTest.ClientApiGenerator.Tests;

public class ClientApiFacadeGeneratorTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public ClientApiFacadeGeneratorTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public async Task Generate()
    {
        var sut = new ClientApiFacadeGenerator();

        var clientApiInfo = new ClientApiClassInfo
        {
            NameSpace = "Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V2",
            Name = "CvV2Facade",
            Methods = new[]
            {
                new ClientApiMethodInfo
                {
                    Name = "CreateCv"
                },
                new ClientApiMethodInfo
                {
                    Name = "CreatePreviousJobExperience"
                }
            }
        };

        var generatedCode = await sut.Generate(clientApiInfo);

        _testOutputHelper.WriteLine("Generated code:");
        _testOutputHelper.WriteLine("-----------------------");
        _testOutputHelper.WriteLine(generatedCode);
    }
}