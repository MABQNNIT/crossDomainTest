using Star.CrossDomainTest.Common.Teleporter.Export.Events;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    public interface IDeleter
    {
        event EventHandler<ScriptExecutingEventArgs>? OnScriptExecuting;
        event EventHandler<ScriptExecutedEventArgs>? OnScriptExecuted;

        Task DeletePerson(string cpr, string databaseName, bool includeHistory, CancellationToken cancellationToken);
    }
}