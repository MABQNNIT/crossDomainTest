namespace Star.CrossDomainTest.Infrastructure.Helpers.Interfaces
{
    public interface ICprGenerator
    {
        string Generate(int age, Func<string, bool> checkIfPersonAlreadyExists, int maxRetries = 10);
        string Generate(int minAge, int maxAge, Func<string, bool> checkIfPersonAlreadyExists, int maxRetries = 10);
    }
}