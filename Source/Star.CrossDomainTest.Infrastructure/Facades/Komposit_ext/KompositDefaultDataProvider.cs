using Star.CrossDomainTest.Infrastructure.Facades.Komposit;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit_ext
{
    internal class KompositDefaultDataProvider : IKompositDefaultDataProvider
    {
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
        public IllnessRegistrationV2Facade.CreateRecoveryRequestDtoWrapper GetDefaultDataForCreateRecoveryInIllnessRegistrationV2Facade()
        {
            throw new NotImplementedException();
        }

        public IllnessRegistrationV2Facade.CreateRecoveryAndBookRequestDtoWrapper GetDefaultDataForReportIllnessRecoveryAndBookInIllnessRegistrationV2Facade()
        {
            throw new NotImplementedException();
        }
    }
}
