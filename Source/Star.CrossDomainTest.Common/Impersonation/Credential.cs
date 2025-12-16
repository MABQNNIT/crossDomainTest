namespace Star.CrossDomainTest.Infrastructure.Impersonation;

internal class Credential
{
    public string Username { get; }
    public string Password { get; }

    public Credential(string username, string password)
    {
        Username = username;
        Password = password;
    }
}
