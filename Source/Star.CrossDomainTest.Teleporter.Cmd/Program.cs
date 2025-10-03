using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Teleporter.Export;
using System.Text.Json;

namespace Star.CrossDomainTest.Teleporter.Cmd
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //await ExportPerson("0000000000", "VisiteringOgStatus");
            await DeletePerson("0000000000", "VisiteringOgStatus");
        }

        private static async Task ExportPerson(string cpr, string databaseName)
        {
            IServiceProvider serviceProvider = BuildServiceProvider();
            IExporter exporter = serviceProvider.GetRequiredService<IExporter>();

            exporter.OnScriptExecuting += (s, a) => Console.WriteLine($"Selecting from {a.Table}");
            exporter.OnScriptExecuted += (s, a) => Console.WriteLine($"Number of rows {a.NumberOfRows}");

            var snapshot = await exporter.Export(cpr, databaseName, true, CancellationToken.None);

            string json = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(@"C:\temp\teleporter1.json", json);
        }

        private static async Task DeletePerson(string cpr, string databaseName)
        {
            IServiceProvider serviceProvider = BuildServiceProvider();
            IDeleter deleter = serviceProvider.GetRequiredService<IDeleter>();
            await deleter.DeletePerson(cpr, databaseName, true, CancellationToken.None);
        }

        private static IServiceProvider BuildServiceProvider()
        {
            IServiceCollection services = new ServiceCollection();
            services.AddSingleton(GetConfiguration());
            services.AddTeleporterExport();
            return services.BuildServiceProvider();
        }

        private static IConfiguration GetConfiguration()
        {
            return new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
        }
    }
}
