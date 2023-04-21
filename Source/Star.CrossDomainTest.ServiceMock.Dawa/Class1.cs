using System.Reflection;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace Star.CrossDomainTest.ServiceMock.Dawa
{
    public class Class1
    {
        static async Task Main(string[] args)
        {
            string resourceName = "Star.CrossDomainTest.ServiceMock.Dawa.Data.json";
            string jsonContent = ReadEmbeddedResource(resourceName);

            using var server = WireMockServer.Start(9876);
            server.Given(
                    Request.Create().WithPath("/hello-world").UsingGet()
                )
                .RespondWith(
                    Response.Create()
                        .WithStatusCode(200)
                        .WithHeader("Content-Type", "text/plain")
                        .WithBody(jsonContent)
                );


            Console.WriteLine("Ready");
            await Task.Delay(10000);
            server.Stop();
        }

        public static string ReadEmbeddedResource(string resourceName)
        {
            var assembly = Assembly.GetExecutingAssembly();
            using Stream stream = assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
            {
                throw new FileNotFoundException($"Resource '{resourceName}' not found.");
            }

            using StreamReader reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}