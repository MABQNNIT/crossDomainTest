using Star.Foundation.Framework.CancellationTokenHandling;

namespace Star.CrossDomainTest.TestDataBuilder
{
    internal class CancellationTokenManager : ICancellationTokenManager
    {
        private CancellationToken _cancellationToken = CancellationToken.None;

        public CancellationToken GetCancellationToken() => _cancellationToken;

        public void SetCancellationToken(CancellationToken cancellationToken)
        {
            _cancellationToken = cancellationToken;
        }
    }
}
