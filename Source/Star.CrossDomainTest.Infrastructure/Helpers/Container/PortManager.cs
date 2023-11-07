namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class PortManager
{
    //the PortManager must remain a singleton so we can ensure unique ports across concurrent running environments
    public static readonly PortManager Instance = new();
    private PortManager() { }
    private int _wireMockPortCounter = 6000;
    private int _sqlPortCounter = 1434;
    private int _webApiPortCounter = 5000;
    private int _webAppPortCounter = 7000;
    private int _rabbitMqGuiPortCounter = 15673;
    private int _rabbitMqServerPortCounter = 5673;

    private static void Increment(ref int portCounter)
    {
        Interlocked.Increment(ref portCounter);
    }

    public int GetIncrementedWireMockPort()
    {
        int port = _wireMockPortCounter;
        Increment(ref _wireMockPortCounter);
        return port;
    }

    public int GetIncrementedSqlPort()
    {
        int port = _sqlPortCounter;
        Increment(ref _sqlPortCounter);
        return port;
    }

    public int GetIncrementedWebApiPort()
    {
        int port = _webApiPortCounter;
        Increment(ref _webApiPortCounter);
        return port;
    }

    public int GetIncrementedWebAppPort()
    {
        int port = _webAppPortCounter;
        Increment(ref _webAppPortCounter);
        return port;
    }

    public int GetIncrementedRabbitMqGuiPort()
    {
        int port = _rabbitMqGuiPortCounter;
        Increment(ref _rabbitMqGuiPortCounter);
        return port;
    }

    public int GetIncrementedRabbitMqServerPort()
    {
        int port = _rabbitMqServerPortCounter;
        Increment(ref _rabbitMqServerPortCounter);
        return port;
    }
}