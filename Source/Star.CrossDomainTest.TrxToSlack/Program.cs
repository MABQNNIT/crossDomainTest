using System.Xml.Linq;
using Microsoft.Extensions.Configuration;
using Star.CrossDomainTest.Infrastructure.Reporting;
using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.TrxToSlack;

class Program
{
    static async Task Main(string[] args)
    {
        var configuration = ConfigurationHelper.GetStarConfigurationRoot();
        var trxPath = ReadConfig(configuration, "TrxPath"); 
        var slackUrl = ReadConfig(configuration, "SlackUrl");
        var pipelineUrl = ReadConfig(configuration, "PipelineUrl");
        var testEnvironmentName = ReadConfig(configuration, "TestEnvironmentName");
        
        XDocument xDoc = XDocument.Load(trxPath);
        var result = TrxParser.ExtractResult(xDoc);
        var markDown = result.PrettyPrintAsMarkDown(testEnvironmentName, pipelineUrl);

        INotifier notifier = new SlackNotifier(slackUrl);
        await notifier.Notify(markDown);
    }

    private static string ReadConfig(IConfigurationRoot configuration, string configName)
    {
        return configuration.GetValue<string>(configName) ?? throw new InvalidOperationException(configName);
    }
}