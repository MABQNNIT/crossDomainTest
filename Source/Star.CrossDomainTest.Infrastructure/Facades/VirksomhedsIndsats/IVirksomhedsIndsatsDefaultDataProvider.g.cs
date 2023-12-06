using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IVirksomhedsIndsatsDefaultDataProvider
    {
        CompanyV1Facade.LockCompanyRequestDtoWrapper GetDefaultDataForLockCompanyInCompanyV1Facade();
        CompanyV1Facade.SetCompanyLogoRequestDtoWrapper GetDefaultDataForSetLogoInCompanyV1Facade();
        CompanyV1Facade.UnlockCompanyRequestDtoWrapper GetDefaultDataForUnlockCompanyInCompanyV1Facade();
        CompanyV1Facade.UpdateCaseworkerRequestDtoWrapper GetDefaultDataForUpdateCaseworkerInCompanyV1Facade();
        CompanyV1Facade.UpdateCompanyRequestDtoWrapper GetDefaultDataForUpdateCompanyInCompanyV1Facade();
        CompanyV2Facade.LockCompanyRequestDtoWrapper GetDefaultDataForLockCompanyInCompanyV2Facade();
        CompanyV2Facade.SetCompanyLogoRequestDtoWrapper GetDefaultDataForSetCompanyLogoInCompanyV2Facade();
        CompanyV2Facade.UnlockCompanyRequestDtoWrapper GetDefaultDataForUnlockCompanyInCompanyV2Facade();
        CompanyContactV1Facade.CreateContactRequestDtoWrapper GetDefaultDataForCreateContactInCompanyContactV1Facade();
        CompanyContactV1Facade.SetMainContactRequestDtoWrapper GetDefaultDataForSetMainContactInCompanyContactV1Facade();
        CompanyContactV1Facade.UpdateContactRequestDtoWrapper GetDefaultDataForUpdateContactInCompanyContactV1Facade();
        CompanyProductionUnitV1Facade.CreateProductionUnitRequestDtoWrapper GetDefaultDataForCreateProductionUnitInCompanyProductionUnitV1Facade();
        CompanyProductionUnitV1Facade.SetProductionUnitLogoRequestDtoWrapper GetDefaultDataForSetLogoInCompanyProductionUnitV1Facade();
        CompanyProductionUnitV1Facade.UpdateProductionUnitRequestDtoWrapper GetDefaultDataForUpdateProductionUnitInCompanyProductionUnitV1Facade();
        JobAdApprovalV1Facade.CloseJobPostingRequestDtoWrapper GetDefaultDataForCloseJobPostingInJobAdApprovalV1Facade();
        JobAdApprovalV1Facade.FurtherProcessJobPostingRequestDtoWrapper GetDefaultDataForFurtherProcessJobPostingInJobAdApprovalV1Facade();
        JobAdApprovalV1Facade.ParkJobPostingRequestDtoWrapper GetDefaultDataForParkJobPostingInJobAdApprovalV1Facade();
        JobAdApprovalFurtherProcessingTemplateV1Facade.SaveFurtherProcessingTemplateRequestDtoWrapper GetDefaultDataForSaveFurtherProcessingTemplateInJobAdApprovalFurtherProcessingTemplateV1Facade();
        JobAdApprovalFurtherProcessingTemplateV1Facade.UpdateFurtherProcessingTemplateRequestDtoWrapper GetDefaultDataForUpdateFurtherProcessingTemplateInJobAdApprovalFurtherProcessingTemplateV1Facade();
        JobAdApprovalIllegalWordV1Facade.SaveIllegalWordRequestDtoWrapper GetDefaultDataForSaveIllegalWordInJobAdApprovalIllegalWordV1Facade();
        JobAdApprovalIllegalWordV1Facade.UpdateIllegalWordRequestDtoWrapper GetDefaultDataForUpdateIllegalWordInJobAdApprovalIllegalWordV1Facade();
        JobAdBatchV1Facade.DeleteQueuedAnkiroEventsForJobAdRequestDtoWrapper GetDefaultDataForDeleteQueuedAnkiroEventsForJobAdInJobAdBatchV1Facade();
        JobAdBatchV1Facade.RegisterActiveBatchJobRequestDtoWrapper GetDefaultDataForRegisterActiveBatchJobInJobAdBatchV1Facade();
        JobannonceV1Facade.CreateOrUpdateJobannonceRequestDtoWrapper GetDefaultDataForCreateJobannonceInJobannonceV1Facade();
        JobannonceV1Facade.SaveJobannonceAsDraftRequestDtoWrapper GetDefaultDataForSaveJobannonceAsDraftInJobannonceV1Facade();
        JobannonceV1Facade.UpdateJobannonceRequestDtoWrapper GetDefaultDataForUpdateJobannonceInJobannonceV1Facade();
        JobordreV1Facade.CreateJobordreRequestDtoWrapper GetDefaultDataForCreateJobordreInJobordreV1Facade();
        JobordreV1Facade.CreateJobordreFormidlingRequestDtoWrapper GetDefaultDataForCreateJobordreFormidlingInJobordreV1Facade();
        JobordreV1Facade.UpdateJobordreRequestDtoWrapper GetDefaultDataForUpdateJobordreInJobordreV1Facade();
        JobordreV1Facade.UpdateJobordreFormidlingRequestDtoWrapper GetDefaultDataForUpdateJobordreFormidlingInJobordreV1Facade();
        JobordreV1Facade.UpdateJobordreStatusRequestDtoWrapper GetDefaultDataForUpdateJobordreStatusInJobordreV1Facade();
        JobordreV2Facade.CreateJobordreRequestDtoWrapper GetDefaultDataForCreateJobordreInJobordreV2Facade();
        JobordreV2Facade.CreateJobordreFormidlingRequestDtoWrapper GetDefaultDataForCreateJobordreFormidlingInJobordreV2Facade();
        JobordreV2Facade.UpdateJobordreRequestDtoWrapper GetDefaultDataForUpdateJobordreInJobordreV2Facade();
        JobordreV2Facade.UpdateJobordreAnsvarRequestDtoWrapper GetDefaultDataForUpdateJobordreAnsvarInJobordreV2Facade();
        JobordreV2Facade.UpdateJobordreFormidlingRequestDtoWrapper GetDefaultDataForUpdateJobordreFormidlingInJobordreV2Facade();
        JobordreV2Facade.UpdateJobordreStatusRequestDtoWrapper GetDefaultDataForUpdateJobordreStatusInJobordreV2Facade();
    }
}
