using Star.Foundation.Framework.CancellationTokenHandling;

namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

internal class DummyCancellationTokenProvider : ICancellationTokenProvider
{
    public CancellationToken GetCancellationToken()
    {
        return CancellationToken.None;
    }
}