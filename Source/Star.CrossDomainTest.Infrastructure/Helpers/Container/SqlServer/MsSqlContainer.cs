namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.SqlServer;

public sealed class MsSqlContainer : DockerContainer
{
    public MsSqlContainer(MsSqlConfiguration configuration, ILogger logger)
        : base(configuration, logger)
    {
    }

    public async Task<ExecResult> ExecScriptAsync(string scriptContent, UsernamePassword credentials)
    {
        var scriptFilePath =
            string.Join("/", string.Empty, "tmp", Guid.NewGuid().ToString("D"), Path.GetRandomFileName());

        await CopyFileAsync(scriptFilePath, Encoding.Default.GetBytes(scriptContent), 493).ConfigureAwait(false);

        return await ExecAsync(
            new[]
            {
                "/opt/mssql-tools/bin/sqlcmd", "-b", "-r", "1", "-U", credentials.UserName, "-P", credentials.Password,
                "-i", scriptFilePath
            }, CancellationToken.None).ConfigureAwait(false);
    }

    public IExtentedEventWrapper GetExtentedEventWrapper()
    {
        return new ExtentedEventWrapper(this);
    }
}