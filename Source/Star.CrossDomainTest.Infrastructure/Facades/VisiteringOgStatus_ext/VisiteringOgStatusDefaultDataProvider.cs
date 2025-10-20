using Star.VisiteringOgStatus.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus_ext
{
    internal class VisiteringOgStatusDefaultDataProvider : IVisiteringOgStatusDefaultDataProvider
    {
        public AktivitetstillaegV1Facade.CreateAktivitetstillaegRequestDtoWrapper GetDefaultDataForCreateAktivitetstillaegInAktivitetstillaegV1Facade()
        {
            throw new NotImplementedException();
        }

        public AktivitetstillaegV1Facade.UpdateAktivitetstillaegRequestDtoWrapper GetDefaultDataForUpdateAktivitetstillaegInAktivitetstillaegV1Facade()
        {
            throw new NotImplementedException();
        }

        public HelbredsbegraensningV1Facade.CreateHelbredsbegraensningRequestDtoWrapper GetDefaultDataForCreateHelbredsbegraensningInHelbredsbegraensningV1Facade()
        {
            throw new NotImplementedException();
        }

        public HelbredsbegraensningV1Facade.UpdateHelbredsbegraensningRequestDtoWrapper GetDefaultDataForUpdateHelbredsbegraensningInHelbredsbegraensningV1Facade()
        {
            throw new NotImplementedException();
        }

        public HelbredsbegraensningV2Facade.CreateHelbredsbegraensningRequestDtoWrapper GetDefaultDataForCreateHelbredsbegraensningInHelbredsbegraensningV2Facade()
        {
            throw new NotImplementedException();
        }

        public HelbredsbegraensningV2Facade.UpdateHelbredsbegraensningRequestDtoWrapper GetDefaultDataForUpdateHelbredsbegraensningInHelbredsbegraensningV2Facade()
        {
            throw new NotImplementedException();
        }

        public PersonSearchV1Facade.PersonAdvancedSearchRequestDtoWrapper GetDefaultDataForGetPersonAdvancedSearchInPersonSearchV1Facade()
        {
            throw new NotImplementedException();
        }

        public PersonVisiteringV1Facade.CreateKontaktgruppeRequestDtoWrapper GetDefaultDataForCreateKontaktgruppeInPersonVisiteringV1Facade()
        {
            PersonVisiteringV1Facade.CreateKontaktgruppeRequestDtoWrapper wrapper = new PersonVisiteringV1Facade.CreateKontaktgruppeRequestDtoWrapper();
            wrapper.ContactGroupIdentifier = null;
            //wrapper.ContactGroupTypeIdentifier = ContactGroupTypeCodeList.Kontanthjaelpsmodtager;
            wrapper.ContactGroupEventTime = DateTime.Now;
            wrapper.ContactGroupStartTime = DateTime.Now;
            wrapper.ContactGroupEndTime = null;
            return wrapper;
        }

        public PersonVisiteringV1Facade.CreatePersonkategoriRequestDtoWrapper GetDefaultDataForCreatePersonkategoriInPersonVisiteringV1Facade()
        {
            throw new NotImplementedException();
        }

        public PersonVisiteringV1Facade.UpdateKontaktgruppeRequestDtoWrapper GetDefaultDataForUpdateKontaktgruppeInPersonVisiteringV1Facade()
        {
            PersonVisiteringV1Facade.UpdateKontaktgruppeRequestDtoWrapper wrapper = new PersonVisiteringV1Facade.UpdateKontaktgruppeRequestDtoWrapper();
            wrapper.ContactGroupEndTime = DateTime.Now;
            wrapper.CorrectionComment = "Afmeldes";
            return wrapper;
        }

        public PersonVisiteringV1Facade.UpdatePersonkategoriRequestDtoWrapper GetDefaultDataForUpdatePersonkategoriInPersonVisiteringV1Facade()
        {
            throw new NotImplementedException();
        }

        public SanktionV1Facade.CreateSanktionRequestDtoWrapper GetDefaultDataForCreateSanktionInSanktionV1Facade()
        {
            throw new NotImplementedException();
        }

        public SanktionV1Facade.UpdateSanktionRequestDtoWrapper GetDefaultDataForUpdateSanktionInSanktionV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnderretningV1Facade.CreateForespoergselPaaYderligereOplysningRequestDtoWrapper GetDefaultDataForCreateForespoergselPaaYderligereOplysningInUnderretningV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnderretningV1Facade.CreateSvarPaaYderligereOplysningRequestDtoWrapper GetDefaultDataForCreateSvarPaaYderligereOplysningInUnderretningV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnderretningV1Facade.CreateUnderretningRequestDtoWrapper GetDefaultDataForCreateUnderretningInUnderretningV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnderretningV1Facade.CreateUnderretningSvarRequestDtoWrapper GetDefaultDataForCreateUnderretningSvarInUnderretningV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnderretningV1Facade.UpdateUnderretningRequestDtoWrapper GetDefaultDataForUpdateUnderretningInUnderretningV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnderretningV1Facade.UpdateUnderretningSvarRequestDtoWrapper GetDefaultDataForUpdateUnderretningSvarInUnderretningV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnderretningV1Facade.DokumentInputDtoWrapper GetDefaultDataForCreateUnderretningDokumentInUnderretningV1Facade()
        {
            throw new NotImplementedException();
        }

        public UnderretningV1Facade.DokumentInputDtoWrapper GetDefaultDataForCreateUnderretningSvarDokumentInUnderretningV1Facade()
        {
            throw new NotImplementedException();
        }

        public AbsenceV1Facade.CreateAbsenceRequestDtoWrapper GetDefaultDataForCreateAbsenceInAbsenceV1Facade()
        {
            throw new NotImplementedException();
        }

        public AbsenceV1Facade.UpdateAbsenceRequestDtoWrapper GetDefaultDataForUpdateAbsenceInAbsenceV1Facade()
        {
            throw new NotImplementedException();
        }

        public EnrollmentV1Facade.CreateEnrollmentRequestDtoWrapper GetDefaultDataForCreateEnrollmentInEnrollmentV1Facade()
        {
            EnrollmentV1Facade.CreateEnrollmentRequestDtoWrapper wrapper = new EnrollmentV1Facade.CreateEnrollmentRequestDtoWrapper();
            wrapper.EnrollmentIdentifier = Guid.NewGuid();
            wrapper.ClientCategoryTypeIdentifier = ClientCategoryTypeCodeList.Dagpengemodtager;
            wrapper.EnrollmentDate = DateTime.Now;
            wrapper.CurrentUnemploymentStatus = CurrentUnemploymentStatusTypeCodeList.FuldLedig;
            wrapper.EnrollmentEventDate = DateTime.Now;
            return wrapper;
        }

        public EnrollmentV1Facade.UpdateEnrollmentRequestDtoWrapper GetDefaultDataForUpdateEnrollmentInEnrollmentV1Facade()
        {
            EnrollmentV1Facade.UpdateEnrollmentRequestDtoWrapper wrapper = new EnrollmentV1Facade.UpdateEnrollmentRequestDtoWrapper();
            wrapper.CurrentUnemploymentStatusType = null;
            wrapper.ClientCategoryType = null;
            DateTime removalDate = DateTime.Now;
            CauseTypeCodeList removalCauseTypeId = CauseTypeCodeList.Iarbejde;
            wrapper.UpdateEnrollmentType = new Star.VisiteringOgStatus.ClientApi.V1.Enrollment.UpdateEnrollmentTypeDto(removalDate, removalCauseTypeId);
            wrapper.EnrollmentEventDate = null;
            wrapper.CorrectionComment = null;
            return wrapper;
        }

        public ScreeningV1Facade.GetNextGroupOfQuestionsRequestDtoWrapper GetDefaultDataForSaveAnswersAndGetNextGroupOfQuestionsInScreeningV1Facade()
        {
            throw new NotImplementedException();
        }

        public ScreeningV1Facade.SaveScreeningRegistrationsRequestDtoWrapper GetDefaultDataForSaveScreeningRegistrationsInScreeningV1Facade()
        {
            throw new NotImplementedException();
        }

        public IllnessRegistrationV1Facade.CreateAdditionalInformationRequestDtoWrapper GetDefaultDataForCreateAdditionalInformationInIllnessRegistrationV1Facade()
        {
            throw new NotImplementedException();
        }

        public IllnessRegistrationV1Facade.CreateIllnessRegistrationRequestDtoWrapper GetDefaultDataForCreateIllnessRegistrationInIllnessRegistrationV1Facade()
        {
            throw new NotImplementedException();
        }

        public IllnessRegistrationV1Facade.DeleteAdditionalInformationRequestDtoWrapper GetDefaultDataForDeleteAdditionalInformationInIllnessRegistrationV1Facade()
        {
            throw new NotImplementedException();
        }

        public IllnessRegistrationV1Facade.UpdateAdditionalInformationRequestDtoWrapper GetDefaultDataForUpdateAdditionalInformationInIllnessRegistrationV1Facade()
        {
            throw new NotImplementedException();
        }

        public IllnessRegistrationV1Facade.UpdateIllnessRegistrationRequestDtoWrapper GetDefaultDataForUpdateIllnessRegistrationInIllnessRegistrationV1Facade()
        {
            throw new NotImplementedException();
        }

        public PersonSearchV1Facade.FindPersonRequestDtoWrapper GetDefaultDataForFindPersonInPersonSearchV1Facade()
        {
            throw new NotImplementedException();
        }

        public IllnessRegistrationV1Facade.CreateRecoveryRequestDtoWrapper GetDefaultDataForCreateRecoveryInIllnessRegistrationV1Facade()
        {
            throw new NotImplementedException();
        }

        public VisiteringOgStatusStatusV2Facade.GetPersonExemptionsRequestDtoWrapper GetDefaultDataForGetPersonExemptionsInVisiteringOgStatusStatusV2Facade()
        {
            throw new NotImplementedException();
        }

        public VisiteringOgStatusStatusV3Facade.GetPersonExemptionsRequestDtoWrapper GetDefaultDataForGetPersonExemptionsInVisiteringOgStatusStatusV3Facade()
        {
            throw new NotImplementedException();
        }

        IllnessRecoveryInformationV1Facade.IllnessRecoveryInformationCreateIllnessRequestDtoWrapper IVisiteringOgStatusDefaultDataProvider.GetDefaultDataForCreateIllnessInIllnessRecoveryInformationV1Facade()
        {
            throw new NotImplementedException();
        }

        public IllnessRecoveryInformationV1Facade.IllnessRecoveryInformationRequestDtoWrapper GetDefaultDataForCreateRecoveryInIllnessRecoveryInformationV1Facade()
        {
            throw new NotImplementedException();
        }

        public SocialAidV1Facade.SaveSocialAidRequestDtoWrapper GetDefaultDataForSaveSocialAidInSocialAidV1Facade()
        {
            throw new NotImplementedException();
        }

        public VisiteringOgStatus.DynamicTextV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }

        public VisiteringOgStatus.DynamicTextV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInDynamicTextV1Facade()
        {
            throw new NotImplementedException();
        }
    }
}
