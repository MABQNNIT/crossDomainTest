using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IVirksomhedsIndsatsDefaultDataProvider
    {
        IllegalWordV1Facade.SaveIllegalWordRequestDtoWrapper GetDefaultDataForSaveIllegalWordInIllegalWordV1Facade();
        IllegalWordV1Facade.UpdateIllegalWordRequestDtoWrapper GetDefaultDataForUpdateIllegalWordInIllegalWordV1Facade();
        JobAdV1Facade.OpretJobannonceForespoergelseDtoWrapper GetDefaultDataForAddJobannonceInJobAdV1Facade();
        JobAdV1Facade.GemJobannonceSomKladdeForespoergelseDtoWrapper GetDefaultDataForSaveJobannonceAsDraftInJobAdV1Facade();
        JobAdV1Facade.OpdaterJobannonceForespoergelseDtoWrapper GetDefaultDataForUpdateJobannonceInJobAdV1Facade();
        JobAdApprovalV1Facade.ApproveJobPostingAndGetNextRequestDtoWrapper GetDefaultDataForApproveJobPostingAndGetNextInJobAdApprovalV1Facade();
        JobAdApprovalV1Facade.CloseJobPostingRequestDtoWrapper GetDefaultDataForCloseJobPostingInJobAdApprovalV1Facade();
        JobAdApprovalV1Facade.FurtherProcessJobPostingAndGetNextRequestDtoWrapper GetDefaultDataForFurtherProcessJobPostingAndGetNextInJobAdApprovalV1Facade();
        JobAdApprovalV1Facade.ParkJobPostingAndGetNextRequestDtoWrapper GetDefaultDataForParkJobPostingAndGetNextInJobAdApprovalV1Facade();
        JobAdApprovalV1Facade.ReleaseJobPostingRequestDtoWrapper GetDefaultDataForReleaseJobPostingInJobAdApprovalV1Facade();
        JobAdApprovalV1Facade.ReopenJobPostingRequestDtoWrapper GetDefaultDataForReopenJobPostingInJobAdApprovalV1Facade();
        JobAdApprovalFurtherProcessingTemplateV1Facade.SaveFurtherProcessingTemplateRequestDtoWrapper GetDefaultDataForSaveFurtherProcessingTemplateInJobAdApprovalFurtherProcessingTemplateV1Facade();
        JobAdApprovalFurtherProcessingTemplateV1Facade.UpdateFurtherProcessingTemplateRequestDtoWrapper GetDefaultDataForUpdateFurtherProcessingTemplateInJobAdApprovalFurtherProcessingTemplateV1Facade();
        JobAdApprovalIllegalWordV1Facade.SaveIllegalWordRequestDtoWrapper GetDefaultDataForSaveIllegalWordInJobAdApprovalIllegalWordV1Facade();
        JobAdApprovalIllegalWordV1Facade.UpdateIllegalWordRequestDtoWrapper GetDefaultDataForUpdateIllegalWordInJobAdApprovalIllegalWordV1Facade();
        JobannonceV1Facade.CreateOrUpdateJobannonceRequestDtoWrapper GetDefaultDataForCreateJobannonceInJobannonceV1Facade();
        JobannonceV1Facade.SaveJobannonceAsDraftRequestDtoWrapper GetDefaultDataForSaveJobannonceAsDraftInJobannonceV1Facade();
        JobannonceV1Facade.UpdateJobannonceRequestDtoWrapper GetDefaultDataForUpdateJobannonceInJobannonceV1Facade();
        JobordreV1Facade.CreateJobordreRequestDtoWrapper GetDefaultDataForCreateJobordreInJobordreV1Facade();
        JobordreV1Facade.CreateJobordreFormidlingRequestDtoWrapper GetDefaultDataForCreateJobordreFormidlingInJobordreV1Facade();
        JobordreV1Facade.UpdateJobordreRequestDtoWrapper GetDefaultDataForUpdateJobordreInJobordreV1Facade();
        JobordreV1Facade.UpdateJobordreFormidlingRequestDtoWrapper GetDefaultDataForUpdateJobordreFormidlingInJobordreV1Facade();
        JobordreV1Facade.UpdateJobordreStatusRequestDtoWrapper GetDefaultDataForUpdateJobordreStatusInJobordreV1Facade();
    }
}
