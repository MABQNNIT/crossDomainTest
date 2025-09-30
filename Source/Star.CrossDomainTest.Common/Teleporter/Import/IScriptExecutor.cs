using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Import
{
    public interface IScriptExecutor
    {
        Task Run(IEnumerable<TableData> allTables, IEnumerable<string> tableSortOrder, string databaseName);
    }
}