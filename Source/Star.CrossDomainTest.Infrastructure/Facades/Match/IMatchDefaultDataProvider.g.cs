using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IMatchDefaultDataProvider
    {
        DynamicTextV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInDynamicTextV1Facade();
        DynamicTextV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInDynamicTextV1Facade();
        JobannonceV1Facade.GetJobAdSearchRequestDtoWrapper GetDefaultDataForGetJobAdsInJobannonceV1Facade();
        JobannonceV1Facade.GetJobAdSearchRequestDtoWrapper GetDefaultDataForGetJobAdsElasticInJobannonceV1Facade();
        JobannonceKlassificeringV1Facade.JobAdClassificationDtoWrapper GetDefaultDataForCreateJobAdClassificationInJobannonceKlassificeringV1Facade();
        PersonJobAdV1Facade.CreateFavoriteJobAdDtoWrapper GetDefaultDataForCreateFavoriteJobAdInPersonJobAdV1Facade();
        PersonJobAdV1Facade.CreateViewedJobAdDtoWrapper GetDefaultDataForCreateViewedJobAdInPersonJobAdV1Facade();
        PersonJobAdV1Facade.DeleteFavoriteJobAdDtoWrapper GetDefaultDataForDeleteFavoriteJobAdInPersonJobAdV1Facade();
        PersonJobAgentV1Facade.CreateJobAgentRequestDtoWrapper GetDefaultDataForCreateJobAgentInPersonJobAgentV1Facade();
        PersonJobAgentV1Facade.UpdateJobAgentRequestDtoWrapper GetDefaultDataForUpdateJobAgentInPersonJobAgentV1Facade();
    }
}
