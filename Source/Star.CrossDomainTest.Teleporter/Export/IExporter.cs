using Star.CrossDomainTest.Teleporter.DomainModel;
using Star.CrossDomainTest.Teleporter.Export.Events;

namespace Star.CrossDomainTest.Teleporter.Export
{
    public interface IExporter
    {
        event EventHandler<ScriptExecutingEventArgs>? OnScriptExecuting;
        event EventHandler<ScriptExecutedEventArgs>? OnScriptExecuted;

        Task<Snapshot> Export(string cpr, string databaseName, bool includeHistory, CancellationToken cancellationToken);
    }
}