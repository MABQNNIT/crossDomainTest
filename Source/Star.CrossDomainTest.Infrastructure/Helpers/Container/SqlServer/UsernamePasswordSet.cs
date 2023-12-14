namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

/// <param name="AppCredential">Credentials for running the application</param>
/// <param name="DeployCredentials">Elevated permissions for setting up/migrate the database</param>
/// <param name="BatchJobCredentials">Credentials for executing batchjobs</param>
public record UsernamePasswordSet(UsernamePassword AppCredential, UsernamePassword? DeployCredentials = null, UsernamePassword? BatchJobCredentials = null)
{
    public IEnumerable<string> GetAllUserNames()
    {
        return new[]
        {
            AppCredential.UserName,
            DeployCredentials?.UserName,
            BatchJobCredentials?.UserName
        }
            .Where(x => x is not null) //it is not mandatory to have all usernames set
            .Where(x=> x != "sa")!; //sa is not considered a user in this context
    }
}