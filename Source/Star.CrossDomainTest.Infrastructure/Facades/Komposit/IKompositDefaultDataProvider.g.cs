using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface IKompositDefaultDataProvider
    {
        EmploymentV1Facade.CreateEmploymentRequestDtoWrapper GetDefaultDataForCreateEmploymentInEmploymentV1Facade();
        EmploymentV1Facade.UpdateEmploymentRequestDtoWrapper GetDefaultDataForUpdateEmploymentInEmploymentV1Facade();
        EnrollmentV1Facade.CreateEnrollmentRequestDtoWrapper GetDefaultDataForCreateEnrollmentInEnrollmentV1Facade();
        EnrollmentV1Facade.EnrollAndBookRequestDtoWrapper GetDefaultDataForEnrollAndBookInEnrollmentV1Facade();
        IllnessRegistrationV1Facade.CreateRecoveryRequestDtoWrapper GetDefaultDataForCreateRecoveryInIllnessRegistrationV1Facade();
        IllnessRegistrationV1Facade.CreateRecoveryAndBookRequestDtoWrapper GetDefaultDataForReportIllnessRecoveryAndBookInIllnessRegistrationV1Facade();
    }
}
