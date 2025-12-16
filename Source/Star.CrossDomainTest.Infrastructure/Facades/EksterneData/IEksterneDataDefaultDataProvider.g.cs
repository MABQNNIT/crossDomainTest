using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IEksterneDataDefaultDataProvider
    {
        BorgerstamdataV1Facade.UpdateBorgerstamdataRequestDtoWrapper GetDefaultDataForUpdateBorgerstamdataInBorgerstamdataV1Facade();
        DynamicTextV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInDynamicTextV1Facade();
        DynamicTextV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInDynamicTextV1Facade();
        JobcenterV1Facade.CreateSubJobcenterRequestDtoWrapper GetDefaultDataForCreateSubJobcenterInJobcenterV1Facade();
        JobcenterV1Facade.UpdateJobcenterOplysningerRequestDtoWrapper GetDefaultDataForUpdateJobcenterOplysningerInJobcenterV1Facade();
        JobcenterV1Facade.UpdateVirksomhedscenterRequestDtoWrapper GetDefaultDataForUpdateVirksomhedscenterInJobcenterV1Facade();
        UnemploymentFundV1Facade.CreateUnemploymentFundBranchDtoWrapper GetDefaultDataForCreateUnemploymentFundBranchInUnemploymentFundV1Facade();
        UnemploymentFundV1Facade.UpdateUnemploymentFundBranchDtoWrapper GetDefaultDataForUpdateUnemploymentFundBranchInUnemploymentFundV1Facade();
        UnemploymentFundV1Facade.UpdateUnemploymentFundInformationDtoWrapper GetDefaultDataForUpdateUnemploymentFundInformationInUnemploymentFundV1Facade();
    }
}
