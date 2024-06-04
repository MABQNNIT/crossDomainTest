namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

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
        return GetNextPortAsync("WireMock", envKey).GetAwaiter().GetResult();
    }

    public int GetIncrementedSqlPort(string envKey)
    {
        return GetNextPortAsync("Sql", envKey).GetAwaiter().GetResult();
    }

    public int GetIncrementedWebApiPort(string envKey)
    {
        return GetNextPortAsync("WebApi", envKey).GetAwaiter().GetResult();
    }

    public int GetIncrementedWebAppPort(string envKey)
    {
        return GetNextPortAsync("WebApp", envKey).GetAwaiter().GetResult();
    }

    public int GetIncrementedRabbitMqGuiPort(string envKey)
    {
        return GetNextPortAsync("RabbitMqGui", envKey).GetAwaiter().GetResult();
    }

    public int GetIncrementedRabbitMqServerPort(string envKey)
    {
        return GetNextPortAsync("RabbitMqServer", envKey).GetAwaiter().GetResult();
    }

    public int GetIncrementedRedisPort(string envKey)
    {
        return GetNextPortAsync("Redis", envKey).GetAwaiter().GetResult();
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

    private Task<int> GetNextPortAsync(string key, string uniqueKey)
    {
        var combinedKey = $"{key}_{uniqueKey}";

        if (_assignedPorts.TryGetValue(combinedKey, out var assignedPort))
        {
            return Task.FromResult(assignedPort);
        }

        lock (_lock)
        {
            if (!_portCounters.TryGetValue(key, out var currentPort))
            {
                throw new ArgumentException($"Unknown key: {key}");
            }

            var newPort = currentPort + 1;
            _portCounters[key] = newPort;
            _assignedPorts[combinedKey] = newPort;

            // Perform a check if the new port is already being used by Docker
            var usedPorts = DockerUtil.GetExposedPortNumbers().Result;
            while (usedPorts.Contains(newPort))
            {
                newPort++;
                _portCounters[key] = newPort;
                _assignedPorts[combinedKey] = newPort;
            }

            return Task.FromResult(newPort);
        }
    }
}
