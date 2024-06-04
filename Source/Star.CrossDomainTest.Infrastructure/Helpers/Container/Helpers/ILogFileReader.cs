namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

public interface ILogFileReader
{
    Task<IEnumerable<string>> ReadLogLines(params LogLevel[] levels);
    Task<IEnumerable<T>> ReadLogLines<T>(params LogLevel[] levels);
    Task<string> ReadLogRaw();
}