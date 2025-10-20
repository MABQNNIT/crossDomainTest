namespace Star.CrossDomainTest.Common.DataAccess
{
    public interface ISyntheticPersonStorage
    {
        Task CreatePerson(SyntheticPerson person, CancellationToken cancellationToken);
        Task<SyntheticPerson?> GetPerson(string civilRegistrationIdentifier, CancellationToken cancellationToken);
        IAsyncEnumerable<SyntheticPerson> GetAllPersons(CancellationToken cancellationToken);
        Task DeletePerson(string civilRegistrationIdentifier, CancellationToken cancellationToken);
    }
}
