using Star.Foundation.Framework.CancellationTokenHandling;

namespace Star.CrossDomainTest.Infrastructure;

internal class DummyCancellationTokenProvider : ICancellationTokenProvider
{
    public CancellationToken GetCancellationToken()
    {
        return CancellationToken.None;
    }
}