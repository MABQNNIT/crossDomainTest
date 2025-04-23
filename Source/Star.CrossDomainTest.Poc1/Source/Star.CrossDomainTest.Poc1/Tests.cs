using Microsoft.Extensions.Configuration;

namespace Star.CrossDomainTest.Poc1.Source.Star.CrossDomainTest.Poc1;

public class Tests
{
    [Test]
    public void Test1()
    {
        PrintConfiguration();
        Console.WriteLine("Testen er kørt");
        Assert.Pass();
    }

    private void PrintConfiguration()
    {
        var configuration = Foundation.Framework.Configuration.ConfigurationHelper.GetStarConfigurationRoot();
        Console.WriteLine("ConfigurationProviders:");
        foreach (var provider in configuration.Providers)
        {
            if (provider is Microsoft.Extensions.Configuration.Json.JsonConfigurationProvider jsonProvider)
            {
                Console.WriteLine($"- {provider.GetType().FullName} (Fil: {jsonProvider.Source.Path})");
            }
            else
            {
                Console.WriteLine($"- {provider.GetType().FullName}");
            }
        }
        Console.WriteLine();
        Console.WriteLine();
        PrintConfiguration(configuration);
    }

    private static void PrintConfiguration(IConfiguration configuration, string parentKey = "")
    {
        foreach (KeyValuePair<string, string?> kvp in configuration.AsEnumerable().OrderBy(x=> x.Key))
        {
            if (!string.IsNullOrEmpty(kvp.Value))
            {
                Console.WriteLine($"{parentKey}{kvp.Key}: {kvp.Value}");
            }
        }
    }
}