namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

public class PortManager
{
    public static readonly PortManager Instance = InitializeAsync();
    private readonly IDictionary<string, int> _portCounters;
    private readonly IDictionary<string, int> _assignedPorts;

    private PortManager(IDictionary<string, int> initialPorts)
    {
        _portCounters = initialPorts;
        _assignedPorts = new Dictionary<string, int>();
    }

    public int GetIncrementedWireMockPort(string envKey)
    {
        return GetNextPortAsync("WireMock", envKey);
    }

    private static PortManager InitializeAsync()
    {
        Dictionary<string, int> portSeries = new()
        {
            { "WireMock", 5000 }
        };

        var usedPorts = DockerUtil.GetExposedPortNumbersAsync().GetAwaiter().GetResult();

        foreach (var key in portSeries.Keys.ToList())
        {
            var nextPort = portSeries[key];
            while (usedPorts.Contains(nextPort)) nextPort++;

            portSeries[key] = nextPort;
        }

        return new PortManager(portSeries);
    }

    private readonly object _lock = new();

    private int GetNextPortAsync(string key, string uniqueKey)
    {
        var combinedKey = $"{key}_{uniqueKey}";

        if (_assignedPorts.TryGetValue(combinedKey, out var assignedPort))
        {
            return assignedPort;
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
            var usedPorts = DockerUtil.GetExposedPortNumbersAsync().GetAwaiter().GetResult();
            while (usedPorts.Contains(newPort))
            {
                newPort++;
                _portCounters[key] = newPort;
                _assignedPorts[combinedKey] = newPort;
            }

            return newPort;
        }
    }
}
