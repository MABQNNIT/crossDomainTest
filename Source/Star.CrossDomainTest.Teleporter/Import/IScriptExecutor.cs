using Star.CrossDomainTest.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Teleporter.Import
{
    public interface IScriptExecutor
    {
        Task Run(IEnumerable<TableData> allTables, IEnumerable<string> tableSortOrder, string databaseName);
    }
}