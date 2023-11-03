namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public class PortManager
{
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
        Increment(ref _wireMockPortCounter);
        return _wireMockPortCounter;
    }

    public int GetIncrementedSqlPort()
    {
        Increment(ref _sqlPortCounter);
        return _sqlPortCounter;
    }

    public int GetIncrementedWebApiPort()
    {
        Increment(ref _webApiPortCounter);
        return _webApiPortCounter;
    }

    public int GetIncrementedWebAppPort()
    {
        Increment(ref _webAppPortCounter);
        return _webAppPortCounter;
    }

    public int GetIncrementedRabbitMqGuiPort()
    {
        Increment(ref _rabbitMqGuiPortCounter);
        return _rabbitMqGuiPortCounter;
    }

    public int GetIncrementedRabbitMqServerPort()
    {
        Increment(ref _rabbitMqServerPortCounter);
        return _rabbitMqServerPortCounter;
    }
}