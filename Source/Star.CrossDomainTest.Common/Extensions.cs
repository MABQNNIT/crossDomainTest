using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;
using Star.Foundation.CrossDomainTestFramework;
using System.Security.Cryptography;
using System.Text;

namespace Star.CrossDomainTest.Common
{
    public static class Extensions
    {
        internal static T Create<T>(this TestDataCreatorFactoryBase<T> creator, IDatabase database) where T : class
        {
            var connection = database.Database.GetConnectionString(true);
            return creator.Create(connection);
        }

        public static string Hash(this string input)
        {
            using (MD5 hash = MD5.Create())
            {
                return string.Join
                (
                    "",
                    from ba in hash.ComputeHash
                    (
                        Encoding.UTF8.GetBytes(input)
                    )
                    select ba.ToString("x2")
                );
            }
        }

        public static string Wrap(this string input, string prefix, string suffix)
        {
            return $"{prefix}{input}{suffix}";
        }
    }
}
