namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface ILogFileReader
{
    Task<IEnumerable<string>> ReadLogLines(params LogLevel[] levels);
}