using Microsoft.Extensions.Configuration;
using Star.Foundation.Framework.Configuration;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    public interface IConnectionStringProvider
    {
        string GetConnectionString(string databaseName);
    }

    internal class ConnectionStringProvider : IConnectionStringProvider
    {
        private readonly IConfiguration _configuration;

        public ConnectionStringProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetConnectionString(string databaseName)
        {
            return ConnectionString.GetDeployConnectionString(_configuration);
        }
    }
}