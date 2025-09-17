namespace Star.CrossDomainTest.Common.Helpers.Interfaces
{
    public interface ICprGenerator
    {
        Task<string> Generate(int age, Func<string, Task<bool>> checkIfPersonAlreadyExists, int maxRetries = 10);
        Task<string> Generate(int minAge, int maxAge, Func<string, Task<bool>> checkIfPersonAlreadyExists, int maxRetries = 10);
    }
}