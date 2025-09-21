using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.Common.DataAccess;

namespace Star.CrossDomainTest.TestDataBuilder
{
    internal class SyntheticPersonProvider : ISyntheticPersonProvider
    {
        private readonly ISyntheticPersonStorage _storage;

        public SyntheticPersonProvider(ISyntheticPersonStorage storage)
        {
            _storage = storage;
        }
        public Task<SyntheticPerson?> GetPerson(string civilRegistrationIdentifier, CancellationToken cancellationToken)
        {
            return _storage.GetPerson(civilRegistrationIdentifier, cancellationToken);
        }

        public IAsyncEnumerable<SyntheticPerson> GetAllPersons(CancellationToken cancellationToken)
        {
            return _storage.GetAllPersons(cancellationToken);
        }
    }
}
