namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

/// <param name="AppCredential">Credentials for running the application</param>
/// <param name="DeployCredentials">Elevated permissions for setting up/migrate the database</param>
/// <param name="BatchjobCredentials">Credentials for executing batchjobs</param>
public record UsernamePasswordSet(UsernamePassword AppCredential, UsernamePassword? DeployCredentials = null, UsernamePassword? BatchjobCredentials = null)
{
    public IEnumerable<string> GetAllUserNames()
    {
        return new[]
        {
            AppCredential.UserName,
            DeployCredentials?.UserName,
            BatchjobCredentials?.UserName
        }.Where(x => x is not null)!; //it is not mandatory to have all usernames set
    }
}