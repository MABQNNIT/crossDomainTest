using Star.CrossDomainTest.Common.Teleporter.DomainModel;

namespace Star.CrossDomainTest.Common.Teleporter.Import
{
    internal class TeleporterEngine : ITeleporterEngine
    {
        private readonly IScriptExecutor _scriptExecutor;

        public TeleporterEngine(IScriptExecutor scriptExecutor)
        {
            _scriptExecutor = scriptExecutor;
        }

        public async Task TeleportAsync(Snapshot snapshop)
        {
            var tablesSorted = TableSorter.GetSortOrder(snapshop.Relations).ToList();

            var tableData = snapshop.Data.ToList();

            await _scriptExecutor.Run(snapshop.Data, tablesSorted, snapshop.DatabaseName);
        }
    }
}
