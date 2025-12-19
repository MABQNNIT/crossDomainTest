using Star.CrossDomainTest.Infrastructure.Facades.EksterneData;
using UnemploymentFundV1Facade = Star.CrossDomainTest.Infrastructure.Facades.EksterneData.UnemploymentFundV1Facade;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData_ext
{
    public class EksterneDataDefaultDataProvider : IEksterneDataDefaultDataProvider
    {
        public JobcenterV1Facade.CreateSubJobcenterRequestDtoWrapper GetDefaultDataForCreateSubJobcenterInJobcenterV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerstamdataV1Facade.UpdateBorgerstamdataRequestDtoWrapper GetDefaultDataForUpdateBorgerstamdataInBorgerstamdataV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobcenterV1Facade.UpdateJobcenterOplysningerRequestDtoWrapper GetDefaultDataForUpdateJobcenterOplysningerInJobcenterV1Facade()
        {
            throw new NotImplementedException();
        }

        public JobcenterV1Facade.UpdateVirksomhedscenterRequestDtoWrapper GetDefaultDataForUpdateVirksomhedscenterInJobcenterV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnemploymentFundV1Facade.CreateUnemploymentFundBranchDtoWrapper GetDefaultDataForCreateUnemploymentFundBranchInUnemploymentFundV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnemploymentFundV1Facade.UpdateUnemploymentFundBranchDtoWrapper GetDefaultDataForUpdateUnemploymentFundBranchInUnemploymentFundV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnemploymentFundV1Facade.UpdateUnemploymentFundInformationDtoWrapper
            GetDefaultDataForUpdateUnemploymentFundInformationInUnemploymentFundV1Facade()
        {
            throw new NotImplementedException();
        }

        public EksterneData.DynamicTextV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }

        public EksterneData.DynamicTextV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }
    }
}
