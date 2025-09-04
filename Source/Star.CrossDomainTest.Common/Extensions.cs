using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes;
using Star.Foundation.CrossDomainTestFramework;

namespace Star.CrossDomainTest.Common
{
    internal static class Extensions
    {
        public static T Create<T>(this TestDataCreatorFactoryBase<T> creator, IDatabase database) where T : class
        {
            var connection = database.Database.GetConnectionString(true);
            return creator.Create(connection);
        }
    }
}
