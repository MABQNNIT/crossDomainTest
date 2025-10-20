using Microsoft.Extensions.Configuration;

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
            var key = $"ConnectionStrings:{databaseName}:DeployConnectionString";
            string? value = _configuration[key]; // svarer til GetValue<string>(key)

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"Missing configuration value for '{key}'. ");
            }
            return value;
        }
    }
}