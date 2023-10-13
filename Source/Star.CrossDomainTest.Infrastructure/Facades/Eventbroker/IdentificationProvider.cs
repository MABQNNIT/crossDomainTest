namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker;

public class IdentificationProvider : IIdentificationProvider
{
    public string GetIdentification(bool throwErrorOnInvalidFormat = true)
    {
        return string.Empty;
    }
}