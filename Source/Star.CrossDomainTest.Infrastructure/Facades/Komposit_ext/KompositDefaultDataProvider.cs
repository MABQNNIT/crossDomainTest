using Star.CrossDomainTest.Infrastructure.Facades.Komposit;
using EmploymentV1Facade = Star.CrossDomainTest.Infrastructure.Facades.Komposit.EmploymentV1Facade;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit_ext
{
    internal class KompositDefaultDataProvider : IKompositDefaultDataProvider
    {
        public EmploymentV1Facade.CreateEmploymentRequestDtoWrapper GetDefaultDataForCreateEmployment2InEmploymentV1Facade()
        {
            throw new NotImplementedException();
        }

        public EmploymentV1Facade.CreateEmploymentRequestDtoWrapper GetDefaultDataForCreateEmploymentInEmploymentV1Facade()
        {
            throw new NotImplementedException();
        }

        public Komposit.EnrollmentV1Facade.CreateEnrollmentRequestDtoWrapper GetDefaultDataForCreateEnrollmentInEnrollmentV1Facade()
        {
            throw new NotImplementedException();
        }

        public Komposit.IllnessRegistrationV1Facade.CreateRecoveryRequestDtoWrapper GetDefaultDataForCreateRecoveryInIllnessRegistrationV1Facade()
        {
            throw new NotImplementedException();
        }

        public Komposit.EnrollmentV1Facade.EnrollAndBookRequestDtoWrapper GetDefaultDataForEnrollAndBookInEnrollmentV1Facade() => throw new NotImplementedException();

        public Komposit.IllnessRegistrationV1Facade.CreateRecoveryAndBookRequestDtoWrapper GetDefaultDataForReportIllnessRecoveryAndBookInIllnessRegistrationV1Facade() => throw new NotImplementedException();

        public EmploymentV1Facade.UpdateEmploymentRequestDtoWrapper GetDefaultDataForUpdateEmployment2InEmploymentV1Facade()
        {
            throw new NotImplementedException();
        }

        public EmploymentV1Facade.UpdateEmploymentRequestDtoWrapper GetDefaultDataForUpdateEmploymentInEmploymentV1Facade() => throw new NotImplementedException();
    }
}
