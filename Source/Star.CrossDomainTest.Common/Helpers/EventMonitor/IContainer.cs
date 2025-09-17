namespace Star.CrossDomainTest.Common.Helpers.EventMonitor;

//THIS IS ONLY FOR TEMP PURPOSES
public interface IContainer
{
    Task<(string Stdout, string Stderr)> GetLogsAsync(bool timestampsEnabled);
    Task<byte[]> ReadFileAsync(string s);
    string Name { get; set; }
}