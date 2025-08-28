using Microsoft.Extensions.Logging;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.Helpers;

public interface ILogReader
{
    Task<IEnumerable<string>> ReadLogLines(params LogLevel[] levels);
    Task<IEnumerable<T>> ReadLogLines<T>(params LogLevel[] levels);
    Task<string> ReadLogRaw();
}