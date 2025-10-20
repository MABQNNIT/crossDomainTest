using Microsoft.Extensions.Logging;
using Star.CrossDomainTest.Common.DataAccess;
using Star.CrossDomainTest.Common.Teleporter.Export;
using Star.Foundation.Framework.Cqs;

namespace Star.CrossDomainTest.Common.Features.BatchJobs
{
    public class DeleteSyntheticPersonsBatchJobFeature : BatchJobFeatureBase<SyntheticPerson>
    {
        private readonly IPersonCentricDatabaseNameProvider _databaseNameProvider;
        private readonly TimeProvider _timeProvider;
        private readonly IDeleter _deleter;
        private readonly ISyntheticPersonStorage _syntheticPersonStorage;

        public DeleteSyntheticPersonsBatchJobFeature(IPersonCentricDatabaseNameProvider databaseNameProvider, TimeProvider timeProvider, IDeleter deleter, ISyntheticPersonStorage syntheticPersonStorage, ILogger logger, IBatchJobHelper batchJobHelper) : base(logger, batchJobHelper)
        {
            _databaseNameProvider = databaseNameProvider;
            _timeProvider = timeProvider;
            _deleter = deleter;
            _syntheticPersonStorage = syntheticPersonStorage;
        }

        public override string GetName() => "DeleteSyntheticPersons";

        protected override bool UseTransactions => false;

        protected override async Task OnExecuteItem(SyntheticPerson item, CancellationToken cancellationToken)
        {
            var databaseNames = _databaseNameProvider.GetDatabaseNames();

            await Parallel.ForEachAsync(databaseNames, async (databaseName, cancellationToken) =>
            {
                await _deleter.DeletePerson(item.CivilRegistrationIdentifier, databaseName, true, cancellationToken);
            });

            await _syntheticPersonStorage.DeletePerson(item.CivilRegistrationIdentifier, cancellationToken);
        }

        protected override async Task<IEnumerable<SyntheticPerson>> OnGetCollection(CancellationToken cancellationToken)
        {
            var persons = await _syntheticPersonStorage.GetAllPersons(cancellationToken).ToListAsync();

            var now = _timeProvider.GetLocalNow();

            return persons.Where(x => x.ExpiryDateTime < now).ToList();
        }
    }
}
