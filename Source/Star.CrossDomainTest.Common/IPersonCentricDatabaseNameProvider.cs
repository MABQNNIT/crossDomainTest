namespace Star.CrossDomainTest.Common
{
    public interface IPersonCentricDatabaseNameProvider
    {
        IEnumerable<string> GetDatabaseNames();
    }
}
