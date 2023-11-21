namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class PortManager
{
    public static readonly PortManager Instance = InitializeAsync().GetAwaiter().GetResult();
    private readonly Dictionary<string, int> _portCounters;

    private PortManager(Dictionary<string, int> initialPorts)
    {
        _portCounters = initialPorts;
    }

    private static async Task<PortManager> InitializeAsync()
    {
        Dictionary<string, int> portSeries = new()
        {
            { "WireMock", 6000 },
            { "Sql", 1434 },
            { "WebApi", 5000 },
            { "WebApp", 7000 },
            { "RabbitMqGui", 15673 },
            { "RabbitMqServer", 5673 }
        };

        var usedPorts = await DockerUtil.GetExposedPortNumbers();

        foreach (var key in portSeries.Keys.ToList())
        {
            int nextPort = portSeries[key];
            while (usedPorts.Contains(nextPort))
            {
                nextPort++;
            }

            portSeries[key] = nextPort;
        }

        return new PortManager(portSeries);
    }

    private int GetNextPort(string key)
    {
        if (_portCounters.TryGetValue(key, out int currentPort))
        {
            int newPort = Interlocked.Increment(ref currentPort);
            _portCounters[key] = newPort;
            return newPort - 1;
        }
        throw new ArgumentException($"Unknown key: {key}");
    }

    public int GetIncrementedWireMockPort() => GetNextPort("WireMock");
    public int GetIncrementedSqlPort() => GetNextPort("Sql");
    public int GetIncrementedWebApiPort() => GetNextPort("WebApi");
    public int GetIncrementedWebAppPort() => GetNextPort("WebApp");
    public int GetIncrementedRabbitMqGuiPort() => GetNextPort("RabbitMqGui");
    public int GetIncrementedRabbitMqServerPort() => GetNextPort("RabbitMqServer");
}