using Star.CrossDomainTest.Infrastructure.Helpers.Interfaces;
using Star.Foundation.Framework.Utilities;
using System.Globalization;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Cpr
{
    public class FakeCprGenerator : ICprGenerator
    {
        private static readonly CprDataItem[] CprDataItems = GetCprData();

        public string Generate(int age, Func<string, bool> checkIfPersonAlreadyExists, int maxRetries = 10)
        {
            return Generate(age, age, checkIfPersonAlreadyExists);
        }

        public string Generate(int minAge, int maxAge, Func<string, bool> checkIfPersonAlreadyExists, int maxRetries = 10)
        {
            ICollection<string> matchingCprs = GetCprsWithAge(minAge, maxAge);

            if (!matchingCprs.Any())
            {
                throw new Exception($"Unable to find cpr with age that meets age requirements");
            }

            string? unusedCpr = matchingCprs.FirstOrDefault(x => !checkIfPersonAlreadyExists(x));
            if (unusedCpr is null)
            {
                throw new Exception("Unable to generate random cpr");
            }

            return unusedCpr;
        }

        private static ICollection<string> GetCprsWithAge(int minAge, int maxAge)
        {
            return CprDataItems.Where(x => x.Age >= minAge && x.Age <= maxAge).Select(x => x.Cpr).ToList();
        }

        private static CprDataItem[] GetCprData()
        {
            return FakeCprRegistry.GetFakeCprs()
                .Where(IsCprValid)
                .Select(x => new CprDataItem(x, AgeAndDateOfBirthCalculator.GetAge(x)))
                .ToArray();
        }

        private static bool IsCprValid(string cpr)
        {
            return DateTime.TryParseExact(cpr.Remove(6), "ddMMyy", new CultureInfo("da-dk"), DateTimeStyles.None, out DateTime _);
        }

        private record CprDataItem(string Cpr, int Age);
    }
}