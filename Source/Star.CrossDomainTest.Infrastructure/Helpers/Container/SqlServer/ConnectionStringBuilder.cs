namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public static class ConnectionStringBuilder
{
    public static string GetConnectionString(string serverNameAndPort, string database, UsernamePassword credentials)
    {
        string conString = $"Server={serverNameAndPort};Database={database}; User Id={credentials.UserName}; Password={credentials.Password};Trusted_Connection=False;TrustServerCertificate=true;Application Name={MsSqlBuilder.ApplicationName}";
        return conString;
    }

    public static string GetConnectionString(string serverNameAndPort, string database)
    {
        return GetConnectionString(serverNameAndPort, database, MsSqlBuilder.SaCredentials);
    }

    public static string GetConnectionString(this DatabaseContext db, bool isLocalhost)
    {
        return db.GetConnectionString(isLocalhost, x => x.AppCredential);
    }

    public static string GetConnectionString(this DatabaseContext db, bool isLocalhost, Func<UsernamePasswordSet, UsernamePassword?> selector)
    {
        UsernamePassword? credentials = selector(db.Credentials);
        if (credentials is null)
        {
            throw new ArgumentNullException("Cannot identify credentials", nameof(credentials));
        }

        return db.Server.GetConnectionString(db.DatabaseName, isLocalhost, credentials);
    }

    public static string GetConnectionString(this DatabaseServer server, string databaseName, bool isLocalhost, UsernamePassword credentials)
    {
        string serverAndPort = isLocalhost ? $".,{server.ExternalPort}" : $"{server.ContainerName},1433";

        var conString = GetConnectionString(serverAndPort, databaseName, credentials);
        return conString;
    }
}