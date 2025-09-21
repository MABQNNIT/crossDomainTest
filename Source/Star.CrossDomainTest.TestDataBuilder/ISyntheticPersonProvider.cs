using Star.CrossDomainTest.Common;

namespace Star.CrossDomainTest.TestDataBuilder
{
    public interface ISyntheticPersonProvider
    {
        Task<SyntheticPerson?> GetPerson(string civilRegistrationIdentifier, CancellationToken cancellationToken);
        IAsyncEnumerable<SyntheticPerson> GetAllPersons(CancellationToken cancellationToken);
    }
}
