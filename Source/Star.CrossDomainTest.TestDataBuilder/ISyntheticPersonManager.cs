using Star.CrossDomainTest.Common;

namespace Star.CrossDomainTest.TestDataBuilder
{
    public interface ISyntheticPersonManager
    {
        Task<SyntheticPerson?> GetPerson(string civilRegistrationIdentifier, CancellationToken cancellationToken);
        IAsyncEnumerable<SyntheticPerson> GetAllPersons(CancellationToken cancellationToken);
        Task DeletePerson(string civilRegistrationIdentifier, CancellationToken cancellationToken);
    }
}
