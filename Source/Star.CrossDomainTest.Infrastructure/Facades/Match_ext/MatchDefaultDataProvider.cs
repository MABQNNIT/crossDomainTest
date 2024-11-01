using Star.CrossDomainTest.Infrastructure.Facades.Match;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match_ext
{
    internal class MatchDefaultDataProvider : IMatchDefaultDataProvider
    {
        public JobannonceKlassificeringV1Facade.JobAdClassificationDtoWrapper GetDefaultDataForCreateJobAdClassificationInJobannonceKlassificeringV1Facade() => throw new NotImplementedException();

        public PersonJobAdV1Facade.CreateViewedJobAdDtoWrapper GetDefaultDataForCreateViewedJobAdInPersonJobAdV1Facade() => throw new NotImplementedException();

        public JobannonceV1Facade.GetJobAdSearchRequestDtoWrapper GetDefaultDataForGetJobAdsInJobannonceV1Facade() => throw new NotImplementedException();
    }
}
