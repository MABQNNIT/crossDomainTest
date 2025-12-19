using Star.CrossDomainTest.Infrastructure.Facades.Match;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match_ext
{
    internal class MatchDefaultDataProvider : IMatchDefaultDataProvider
    {
        public PersonJobAdV1Facade.CreateFavoriteJobAdDtoWrapper GetDefaultDataForCreateFavoriteJobAdInPersonJobAdV1Facade() => throw new NotImplementedException();

        public JobannonceKlassificeringV1Facade.JobAdClassificationDtoWrapper GetDefaultDataForCreateJobAdClassificationInJobannonceKlassificeringV1Facade() => throw new NotImplementedException();

        public PersonJobAdV1Facade.CreateViewedJobAdDtoWrapper GetDefaultDataForCreateViewedJobAdInPersonJobAdV1Facade() => throw new NotImplementedException();

        public PersonJobAdV1Facade.DeleteFavoriteJobAdDtoWrapper GetDefaultDataForDeleteFavoriteJobAdInPersonJobAdV1Facade() => throw new NotImplementedException();
        public PersonJobAgentV1Facade.CreateJobAgentRequestDtoWrapper GetDefaultDataForCreateJobAgentInPersonJobAgentV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobannonceV1Facade.GetJobAdSearchRequestDtoWrapper GetDefaultDataForGetJobAdsInJobannonceV1Facade() => throw new NotImplementedException();

        public PersonJobAgentV1Facade.UpdateJobAgentRequestDtoWrapper GetDefaultDataForUpdateJobAgentInPersonJobAgentV1Facade()
        {
            throw new NotImplementedException();
        }

        public Match.DynamicTextV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }

        public Match.DynamicTextV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobannonceV1Facade.GetJobAdSearchRequestDtoWrapper GetDefaultDataForGetJobAdsElasticInJobannonceV1Facade()
        {
            throw new NotImplementedException();
        }
    }
}
