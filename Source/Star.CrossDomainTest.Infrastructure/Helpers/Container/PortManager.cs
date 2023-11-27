namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class PortManager
{
    //Runs as a singleton to make sure that all tests are given unique and continuously increasing port numbers.
    public static readonly PortManager Instance = InitializeAsync().GetAwaiter().GetResult();
    private readonly IDictionary<string, int> _portCounters;
    private PortManager(IDictionary<string, int> initialPorts)
    {
        _portCounters = initialPorts;
    }

    public int GetIncrementedWireMockPort() => GetNextPort("WireMock");
    public int GetIncrementedSqlPort() => GetNextPort("Sql");
    public int GetIncrementedWebApiPort() => GetNextPort("WebApi");
    public int GetIncrementedWebAppPort() => GetNextPort("WebApp");
    public int GetIncrementedRabbitMqGuiPort() => GetNextPort("RabbitMqGui");
    public int GetIncrementedRabbitMqServerPort() => GetNextPort("RabbitMqServer");
    private int _redisCounter = 6379;

    private static async Task<PortManager> InitializeAsync()
    {
        //Let's define several port series which makes all our types of
        //container run in curtain "port-namespace". The numbers randomly chosen.
        //Event receivers/batch jobs are not included as they do not expose any port
        Dictionary<string, int> portSeries = new()
        {
            { "WireMock", 5000 },
            { "WebApi", 6000 },
            { "WebApp", 7000 },
            { "Sql", 1434 },            //don't occupy the default sql server port on 1433
            { "RabbitMqGui", 15673 },   //don't occupy the default rabbit UI port on 15672
            { "RabbitMqServer", 5673 }  //don't occupy the default rabbit port on 5672
        };

        //get all ports that are currently exposed (=occupied) in Docker
        ICollection<int> usedPorts = await DockerUtil.GetExposedPortNumbers();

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

    public int GetIncrementedRedisPort()
    {
        int port = _redisCounter;
        Increment(ref _redisCounter);
        return port;
    }

    public int GetIncrementedRedisPort()
    {
        int port = _redisCounter;
        Increment(ref _redisCounter);
        return port;
    }
}