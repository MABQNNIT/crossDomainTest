using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IKompositDefaultDataProvider
    {
        EnrollmentV1Facade.CreateEnrollmentRequestDtoWrapper GetDefaultDataForCreateEnrollmentInEnrollmentV1Facade();
        EnrollmentV1Facade.EnrollAndBookRequestDtoWrapper GetDefaultDataForEnrollAndBookInEnrollmentV1Facade();
        IllnessRegistrationV1Facade.CreateRecoveryRequestDtoWrapper GetDefaultDataForCreateRecoveryInIllnessRegistrationV1Facade();
        IllnessRegistrationV1Facade.CreateRecoveryAndBookRequestDtoWrapper GetDefaultDataForReportIllnessRecoveryAndBookInIllnessRegistrationV1Facade();
        IllnessRegistrationV2Facade.CreateRecoveryRequestDtoWrapper GetDefaultDataForCreateRecoveryInIllnessRegistrationV2Facade();
        IllnessRegistrationV2Facade.CreateRecoveryAndBookRequestDtoWrapper GetDefaultDataForReportIllnessRecoveryAndBookInIllnessRegistrationV2Facade();
    }
}
