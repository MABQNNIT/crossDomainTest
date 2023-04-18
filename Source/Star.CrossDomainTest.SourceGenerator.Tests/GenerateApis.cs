using Xunit;

namespace Star.CrossDomainTest.SourceGenerator.Tests;


public class GenerateApis
{
    [Fact]
    public void GenerateClientApis()
    {
        var apis = new[]
        {
            typeof(Star.JobSearch.ClientApi.V2.Cv.CvClient)
        };

        var clientApis = apis.Select(a => new ClientApiInfo
        {
            Name = a.Name
        });

    }
}

