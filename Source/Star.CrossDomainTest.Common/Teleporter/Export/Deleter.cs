using Star.CrossDomainTest.Common.Teleporter.Audit;
using Star.CrossDomainTest.Common.Teleporter.DomainModel;
using Star.CrossDomainTest.Common.Teleporter.Export.Domain;
using Star.CrossDomainTest.Common.Teleporter.Export.Events;
using Star.Foundation.Framework.Logging.Audit;

namespace Star.CrossDomainTest.Common.Teleporter.Export
{
    internal class Deleter : IDeleter
    {
        private readonly RelationFetcher _relationFetcher;
        private readonly HierarchyResolver _hierarchyResolver;
        private readonly HierarchyOptimizer _hierarchyOptimizer;
        private readonly ScriptAssembler _scriptAssembler;
        private readonly ScriptExecutor _scriptExecutor;
        private readonly HierarchyVisualizer _hierarchyVisualizer;
        private readonly TemporalTableFetcher _temporalTableFetcher;
        private readonly IAuditLogger _auditLogger;

        public event EventHandler<ScriptExecutingEventArgs>? OnScriptExecuting;
        public event EventHandler<ScriptExecutedEventArgs>? OnScriptExecuted;

        public Deleter(RelationFetcher relationFetcher, HierarchyResolver hierarchyResolver, HierarchyOptimizer hierarchyOptimizer, ScriptAssembler scriptAssembler, ScriptExecutor scriptExecutor, HierarchyVisualizer hierarchyVisualizer, TemporalTableFetcher temporalTableFetcher, IAuditLogger auditLogger)
        {
            _relationFetcher = relationFetcher;
            _hierarchyResolver = hierarchyResolver;
            _hierarchyOptimizer = hierarchyOptimizer;
            _scriptAssembler = scriptAssembler;
            _scriptExecutor = scriptExecutor;
            _hierarchyVisualizer = hierarchyVisualizer;
            _temporalTableFetcher = temporalTableFetcher;
            _auditLogger = auditLogger;
            _scriptExecutor.OnScriptExecuting += (s, a) => OnScriptExecuting?.Invoke(s, a);
            _scriptExecutor.OnScriptExecuted += (s, a) => OnScriptExecuted?.Invoke(s, a);
        }

        public async Task DeletePerson(string cpr, string databaseName, bool includeHistory, CancellationToken cancellationToken)
        {
            _auditLogger.Audit(TeleporterDelete.Instance, new AuditMessage<string>(cpr, databaseName));
            List<ForeignKeyRelation> relations = await _relationFetcher.Fetch(databaseName, cancellationToken).ToListAsync();
            List<SystemVersionedTable> systemVersionedTables = await _temporalTableFetcher.GetSystemVersionedTables(databaseName, cancellationToken).ToListAsync();

            string rootTableName = "Person";
            if (databaseName == "Medlemskabstilknytning")
            {
                rootTableName = "CivilRegistrationIdentifierArchive";
            }

            Node hierarchy = _hierarchyResolver.Resolve(relations, false, rootTableName);

            _hierarchyOptimizer.Optimize(hierarchy, relations);

            var deleteOrder = new TableSorter().GetDeleteOrder(relations);

            string output = _hierarchyVisualizer.Visualize(hierarchy);

            var queryDefinitions = _scriptAssembler.GetQueryDefinitions(hierarchy);

            await _scriptExecutor.ExecuteDeleteScripts(cpr, databaseName, queryDefinitions, deleteOrder, systemVersionedTables, cancellationToken);
        }
    }
}
