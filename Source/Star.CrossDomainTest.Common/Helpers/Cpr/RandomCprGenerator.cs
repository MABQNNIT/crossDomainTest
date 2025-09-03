using Star.CrossDomainTest.Common.Helpers.Interfaces;

namespace Star.CrossDomainTest.Common.Helpers.Cpr;

public class RandomCprGenerator : ICprGenerator
{
    public async Task<string> Generate(int age, Func<string, Task<bool>> checkIfPersonAlreadyExists, int maxRetries = 10)
    {
        for (int i = 0; i < maxRetries; i++)
        {
            string cpr = GenerateCprWithAge(age);
            if (!await checkIfPersonAlreadyExists(cpr))
            {
                return cpr;
            }
        }
        throw new Exception("Unable to generate random cpr");
    }

    public async Task<string> Generate(int minAge, int maxAge, Func<string, Task<bool>> checkIfPersonAlreadyExists, int maxRetries = 10)
    {
        for (int i = 0; i < maxRetries; i++)
        {
            int age = Random.Shared.Next(minAge, maxAge);
            string cpr = GenerateCprWithAge(age);
            if (!await checkIfPersonAlreadyExists(cpr))
            {
                return cpr;
            }
        }
        throw new Exception("Unable to generate random cpr");
    }

    private string GenerateCprWithAge(int age)
    {
        DateTime birthDate = DateTime.Today.AddYears(-age).AddDays(-Random.Shared.Next(264));
        int seventhDigit = birthDate.Year < 2000 ? Random.Shared.Next(4) : Random.Shared.Next(5, 9);

        string cpr = birthDate.ToString("ddMMyy") + seventhDigit + Random.Shared.Next(1000).ToString().PadLeft(3, '0');
        return cpr;
    }
}