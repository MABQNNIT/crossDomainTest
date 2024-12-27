namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public static class ConnectionStringBuilder
{
    public static string GetConnectionString(this DatabaseContext context)
    {
        return GetConnectionString(context.DatabaseName);
    }

    public static string GetConnectionString(string database)
    {
        string conString = $"Server=localhost,30007;Database={database}; User Id=sa; Password=Admin12345;Trusted_Connection=False;TrustServerCertificate=true;Application Name={MsSqlBuilder.ApplicationName}";
        return conString;
    }
}