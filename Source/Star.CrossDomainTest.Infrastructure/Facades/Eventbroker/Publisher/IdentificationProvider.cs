namespace Star.CrossDomainTest.Infrastructure.Facades.Eventbroker.Publisher;

public class IdentificationProvider : IIdentificationProvider
{
    public string GetIdentification(bool throwErrorOnInvalidFormat = true)
    {
        return string.Empty;
    }
}