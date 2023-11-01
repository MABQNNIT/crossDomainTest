namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public static class ConnectionStringBuilder
{
    public static string BuildConnectionString(string serverNameAndPort, string database, UsernamePassword credentials)
    {
        string conString = $"Server={serverNameAndPort};Database={database}; User Id={credentials.UserName}; Password={credentials.Password};Trusted_Connection=False;TrustServerCertificate=true;Application Name={MsSqlBuilder.ApplicationName}";
        return conString;
    }

    public static string BuildConnectionString(string serverNameAndPort, string database)
    {
        return BuildConnectionString(serverNameAndPort, database, MsSqlBuilder.SaCredentials);
    }
}