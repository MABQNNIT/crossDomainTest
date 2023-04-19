using FluentAssertions;
using Star.JobSearch.ClientApi.V2.Cv;
using Xunit;
using Xunit.Abstractions;

namespace Star.CrossDomainTest.ClientApiGenerator.Tests;

public class ClientApiClassInfoFactoryTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public ClientApiClassInfoFactoryTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public async Task GetClassInfo_should_create_ClassInfo()
    {
        var sut = new ClientApiClassInfoFactory();
        var infos = sut.GetClassInfo(typeof(CvClient));

        infos.Methods.Should().HaveCount(208);

        var methodsString = string.Join(Environment.NewLine, infos.Methods.Select(m => $"{m}{Environment.NewLine}"));

        _testOutputHelper.WriteLine(methodsString);
    }

    [Fact]
    public async Task CanHandleGenericReturnValue()
    {

        var sut = new ClientApiClassInfoFactory();
        var infos = sut.GetClassInfo(typeof(Dummy));

        var methodsString = string.Join(Environment.NewLine, infos.Methods.Select(m => $"{m}{Environment.NewLine}"));

        _testOutputHelper.WriteLine(methodsString);

    }
}

internal class Dummy
{
    public void DummyMethod()
    {

    }
}