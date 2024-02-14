namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class PortManager
{
    public static readonly PortManager Instance = InitializeAsync().GetAwaiter().GetResult();
    private readonly IDictionary<string, int> _portCounters;
    private readonly IDictionary<string, int> _assignedPorts;

    private PortManager(IDictionary<string, int> initialPorts)
    {
        _portCounters = initialPorts;
        _assignedPorts = new Dictionary<string, int>();
    }

    public int GetIncrementedWireMockPort(string envKey)
    {
        return GetNextPort("WireMock", envKey);
    }

    public int GetIncrementedSqlPort(string envKey)
    {
        return GetNextPort("Sql", envKey);
    }

    public int GetIncrementedWebApiPort(string envKey)
    {
        return GetNextPort("WebApi", envKey);
    }

    public int GetIncrementedWebAppPort(string envKey)
    {
        return GetNextPort("WebApp", envKey);
    }

    public int GetIncrementedRabbitMqGuiPort(string envKey)
    {
        return GetNextPort("RabbitMqGui", envKey);
    }


    public int GetIncrementedRabbitMqServerPort(string envKey)
    {
        return GetNextPort("RabbitMqServer", envKey);
    }

    public int GetIncrementedRedisPort(string envKey)
    {
        return GetNextPort("Redis", envKey);
    }


    private static async Task<PortManager> InitializeAsync()
    {
        Dictionary<string, int> portSeries = new()
        {
            { "WireMock", 5000 },
            { "WebApi", 6000 },
            { "WebApp", 7000 },
            { "Sql", 1434 },
            { "RabbitMqGui", 15673 },
            { "RabbitMqServer", 5673 },
            { "Redis", 6379 }
        };

        var usedPorts = await DockerUtil.GetExposedPortNumbers();

        foreach (var key in portSeries.Keys.ToList())
        {
            var nextPort = portSeries[key];
            while (usedPorts.Contains(nextPort)) nextPort++;

            portSeries[key] = nextPort;
        }

        return new PortManager(portSeries);
    }

    private readonly object _lock = new();

    private int GetNextPort(string key, string uniqueKey)
    {
        var combinedKey = $"{key}_{uniqueKey}";

        if (_assignedPorts.TryGetValue(combinedKey, out var assignedPort))
        {
            return assignedPort;
        }
        else
        {
            lock (_lock)
            {
                if (!_portCounters.TryGetValue(key, out var currentPort))
                {
                    throw new ArgumentException($"Unknown key: {key}");
                }

                var newPort = currentPort + 1;
                _portCounters[key] = newPort;
                _assignedPorts[combinedKey] = newPort;
                return newPort;
            }
        }
    }


}