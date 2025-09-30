using Star.CrossDomainTest.Common.Teleporter.DomainModel;
using Star.CrossDomainTest.Common.Teleporter.Export.Events;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    public interface IExporter
    {
        event EventHandler<ScriptExecutingEventArgs>? OnScriptExecuting;
        event EventHandler<ScriptExecutedEventArgs>? OnScriptExecuted;

        Task<Snapshot> Export(string cpr, string databaseName, bool includeHistory, CancellationToken cancellationToken);
    }
}