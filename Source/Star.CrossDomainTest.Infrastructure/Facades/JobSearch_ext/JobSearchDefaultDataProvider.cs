using Star.JobSearch.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch_ext;
public class JobSearchDefaultDataProvider : IJobSearchDefaultDataProvider
{
    public CvSoegeV1Facade.SearchTextInputDtoWrapper GetDefaultDataForFritekstsoegningInCvSoegeV1Facade()
    {
        return new CvSoegeV1Facade.SearchTextInputDtoWrapper
        {
            Soegeid = Guid.NewGuid(),
            Sidenummer = 1,
            ResultatPrSide = 3,
            GraenseForGrupper = 1,
        };
    }

    public CvV2Facade.CreateAbilityRequestDtoWrapper GetDefaultDataForCreateAbilityInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateAbilityRequestDtoWrapper GetDefaultDataForCreateAbilityInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateCertificationRequestDtoWrapper GetDefaultDataForCreateCertificationInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateCertificationRequestDtoWrapper GetDefaultDataForCreateCertificationInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateCourseRequestDtoWrapper GetDefaultDataForCreateCourseInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateCourseRequestDtoWrapper GetDefaultDataForCreateCourseInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateCvReferenceRequestDtoWrapper GetDefaultDataForCreateCvReferenceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateCvReferenceRequestDtoWrapper GetDefaultDataForCreateCvReferenceInCvV3Facade() => throw new NotImplementedException();
    public CvPresentationV1Facade.CreateCvRestrictedAccessToRequestDtoWrapper GetDefaultDataForCreateCvRestrictedAccessToInCvPresentationV1Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateDriversLicenseDtoWrapper GetDefaultDataForCreateDriversLicenseInCvV2Facade() => throw new NotImplementedException();

    public CvV3Facade.CreateDriversLicenseDtoWrapper GetDefaultDataForCreateDriversLicenseInCvV3Facade()
    {
        return new CvV3Facade.CreateDriversLicenseDtoWrapper()
        {
            DriverLicenseType = DriverLicenseTypeCodeList.AM
        };
    }

    public CvV2Facade.CreateEducationRequestDtoWrapper GetDefaultDataForCreateEducationInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateEducationRequestDtoWrapper GetDefaultDataForCreateEducationInCvV3Facade()
    {
        CvV3Facade.CreateEducationRequestDtoWrapper wrapper = new CvV3Facade.CreateEducationRequestDtoWrapper()
        {
            Title = "Uddannelse",
            Description = "Beskrivelse af uddannelse",
            LocationName = "Danmark",
            Start = DateTime.Today.AddYears(-6),
            End = DateTime.Today.AddYears(-3),
            EducationTypeId = null,
            EducationLevelType = EducationLevelTypeCodeList.GymnasialeUddannelse

        };
        return wrapper;
    }
    public CvV2Facade.CreateEverydayLifeInfoRequestDtoWrapper GetDefaultDataForCreateEverydayLifeInfoInCvV2Facade() => new CvV2Facade.CreateEverydayLifeInfoRequestDtoWrapper { Description = "My everyday life" };
    public CvV3Facade.CreateEverydayLifeInfoRequestDtoWrapper GetDefaultDataForCreateEverydayLifeInfoInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateItExperienceRequestDtoWrapper GetDefaultDataForCreateItExperienceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateItExperienceRequestDtoWrapper GetDefaultDataForCreateItExperienceInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateJobConditionRequestDtoWrapper GetDefaultDataForCreateJobConditionInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateJobConditionRequestDtoWrapper GetDefaultDataForCreateJobConditionInCvV3Facade()
    {
        CvV3Facade.CreateJobConditionRequestDtoWrapper wrapper = new CvV3Facade.CreateJobConditionRequestDtoWrapper();
        wrapper.JobConditionTypeId = JobConditionTypeCodeList.MidlertidigtJob;
        wrapper.PartTimeMinimumHours = 10;
        wrapper.PartTimeMaximumHours = 21;
        return wrapper;
    }
    public JoboenskeV1Facade.JoboenskerDtoWrapper GetDefaultDataForCreateJoboenskerInJoboenskeV1Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateMotivationForJobRequestDtoWrapper GetDefaultDataForCreateMotivationForJobInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateMotivationForJobRequestDtoWrapper GetDefaultDataForCreateMotivationForJobInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateOtherExperienceRequestDtoWrapper GetDefaultDataForCreateOtherExperienceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateOtherExperienceRequestDtoWrapper GetDefaultDataForCreateOtherExperienceInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreatePreviousJobExperienceRequestDtoWrapper GetDefaultDataForCreatePreviousJobExperienceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreatePreviousJobExperienceRequestDtoWrapper GetDefaultDataForCreatePreviousJobExperienceInCvV3Facade()
    {
        CvV3Facade.CreatePreviousJobExperienceRequestDtoWrapper wrapper = new CvV3Facade.CreatePreviousJobExperienceRequestDtoWrapper();
        wrapper.Title = "Tidligere erfaring";
        wrapper.ConceptUriDa = "http://data.star.dk/esco/occupation/88f9ea64-3b98-4a98-b0a9-dde1208e1768";
        wrapper.AliasIdentifier = null;
        wrapper.Employer = "Arbejdsgiver";
        wrapper.Description = "Spændende job";
        wrapper.SkillsGained = "Gode skills";
        wrapper.Start = DateTime.Today.AddYears(-2);
        wrapper.End = DateTime.Today.AddYears(-1);
        return wrapper;
    }
    public CvV2Facade.CreateProfessionalProfileInfoRequestDtoWrapper GetDefaultDataForCreateProfessionalProfileInfoInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateProfessionalProfileInfoRequestDtoWrapper GetDefaultDataForCreateProfessionalProfileInfoInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateProfilePictureRequestDtoWrapper GetDefaultDataForCreateProfilePictureInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateProfilePictureRequestDtoWrapper GetDefaultDataForCreateProfilePictureInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateQualificationRequestDtoWrapper GetDefaultDataForCreateQualificationInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateQualificationRequestDtoWrapper GetDefaultDataForCreateQualificationInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateSignLanguageRequestDtoWrapper GetDefaultDataForCreateSignLanguageInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateSignLanguageRequestDtoWrapper GetDefaultDataForCreateSignLanguageInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateSpecialConsiderationsInfoRequestDtoWrapper GetDefaultDataForCreateSpecialConsiderationsInfoInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateSpecialConsiderationsInfoRequestDtoWrapper GetDefaultDataForCreateSpecialConsiderationsInfoInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateSpokenLanguageRequestDtoWrapper GetDefaultDataForCreateSpokenLanguageInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateSpokenLanguageRequestDtoWrapper GetDefaultDataForCreateSpokenLanguageInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.CreateVolunteeringExperienceRequestDtoWrapper GetDefaultDataForCreateVolunteeringExperienceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.CreateVolunteeringExperienceRequestDtoWrapper GetDefaultDataForCreateVolunteeringExperienceInCvV3Facade() => throw new NotImplementedException();
    public CvPresentationV1Facade.DeleteCvRestrictedAccessToRequestDtoWrapper GetDefaultDataForDeleteCvRestrictedAccessToInCvPresentationV1Facade() => throw new NotImplementedException();
    public CvSoegeV1Facade.SearchTextInputDtoWrapper GetDefaultDataForPerformFritekstsoegningInCvSoegeV1Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateAbilityRequestDtoWrapper GetDefaultDataForUpdateAbilityInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateAbilityRequestDtoWrapper GetDefaultDataForUpdateAbilityInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateCertificationRequestDtoWrapper GetDefaultDataForUpdateCertificationsInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateCertificationRequestDtoWrapper GetDefaultDataForUpdateCertificationsInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateCourseRequestDtoWrapper GetDefaultDataForUpdateCourseInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateCourseRequestDtoWrapper GetDefaultDataForUpdateCourseInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateCvAvailabilityRequestDtoWrapper GetDefaultDataForUpdateCvAvailabilityInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateCvAvailabilityRequestDtoWrapper GetDefaultDataForUpdateCvAvailabilityInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateCvReferenceRequestDtoWrapper GetDefaultDataForUpdateCvReferenceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateCvReferenceRequestDtoWrapper GetDefaultDataForUpdateCvReferenceInCvV3Facade() => throw new NotImplementedException();
    public CvWorkflowV1Facade.UpdateCvStatusRequestDtoWrapper GetDefaultDataForUpdateCvStatusInCvWorkflowV1Facade() => new();
    public CvWorkflowV2Facade.UpdateCvStatusRequestDtoWrapper GetDefaultDataForUpdateCvStatusInCvWorkflowV2Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateEducationRequestDtoWrapper GetDefaultDataForUpdateEducationInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateEducationRequestDtoWrapper GetDefaultDataForUpdateEducationInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateEverydayLifeInfoRequestDtoWrapper GetDefaultDataForUpdateEverydayLifeInfoInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateEverydayLifeInfoRequestDtoWrapper GetDefaultDataForUpdateEverydayLifeInfoInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateItExperienceRequestDtoWrapper GetDefaultDataForUpdateItExperienceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateItExperienceRequestDtoWrapper GetDefaultDataForUpdateItExperienceInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateJobConditionRequestDtoWrapper GetDefaultDataForUpdateJobConditionInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateJobConditionRequestDtoWrapper GetDefaultDataForUpdateJobConditionInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateMotivationForJobRequestDtoWrapper GetDefaultDataForUpdateMotivationForJobInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateMotivationForJobRequestDtoWrapper GetDefaultDataForUpdateMotivationForJobInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateOtherExperienceRequestDtoWrapper GetDefaultDataForUpdateOtherExperienceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateOtherExperienceRequestDtoWrapper GetDefaultDataForUpdateOtherExperienceInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdatePreviousJobExperienceRequestDtoWrapper GetDefaultDataForUpdatePreviousJobExperienceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdatePreviousJobExperienceRequestDtoWrapper GetDefaultDataForUpdatePreviousJobExperienceInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateProfessionalProfileInfoRequestDtoWrapper GetDefaultDataForUpdateProfessionalProfileInfoInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateProfessionalProfileInfoRequestDtoWrapper GetDefaultDataForUpdateProfessionalProfileInfoInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateProfilePictureRequestDtoWrapper GetDefaultDataForUpdateProfilePictureInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateProfilePictureRequestDtoWrapper GetDefaultDataForUpdateProfilePictureInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateQualificationRequestDtoWrapper GetDefaultDataForUpdateQualificationInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateQualificationRequestDtoWrapper GetDefaultDataForUpdateQualificationInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateSpecialConsiderationsInfoRequestDtoWrapper GetDefaultDataForUpdateSpecialConsiderationsInfoInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateSpecialConsiderationsInfoRequestDtoWrapper GetDefaultDataForUpdateSpecialConsiderationsInfoInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateSpokenLanguageRequestDtoWrapper GetDefaultDataForUpdateSpokenLanguageInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateSpokenLanguageRequestDtoWrapper GetDefaultDataForUpdateSpokenLanguageInCvV3Facade() => throw new NotImplementedException();
    public CvV2Facade.UpdateVolunteeringExperienceRequestDtoWrapper GetDefaultDataForUpdateVolunteeringExperienceInCvV2Facade() => throw new NotImplementedException();
    public CvV3Facade.UpdateVolunteeringExperienceRequestDtoWrapper GetDefaultDataForUpdateVolunteeringExperienceInCvV3Facade() => throw new NotImplementedException();

    public JoboenskeV2Facade.JoboenskerDtoWrapper GetDefaultDataForCreateJoboenskerInJoboenskeV2Facade() => throw new NotImplementedException();

    public JoboenskeV2Facade.JoboenskeUpdateDtoWrapper GetDefaultDataForUpdateJoboenskeInJoboenskeV2Facade() => throw new NotImplementedException();

    public JoblogV1Facade.CreateJoblogOtherEntryRequestDtoWrapper GetDefaultDataForCreateAndenLogningInJoblogV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.CreateJoblogEntryRequestDtoWrapper GetDefaultDataForCreateJoblogInJoblogV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.CreateJoblogDocumentRequestDtoWrapper GetDefaultDataForCreateJoblogDocumentInJoblogV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.CreateJoblogOtherEntryRequestDtoWrapper GetDefaultDataForCreateJoblogOtherEntryInJoblogV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.SetJobSearchEntryStatusRequestDtoWrapper GetDefaultDataForSetJobSearchEntryStatusInJoblogV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.SetOtherEntryStatusRequestDtoWrapper GetDefaultDataForSetOtherEntryStatusInJoblogV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.UpdateJoblogEntryRequestDtoWrapper GetDefaultDataForUpdateJoblogInJoblogV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.UpdateJoblogDocumentRequestDtoWrapper GetDefaultDataForUpdateJoblogDocumentInJoblogV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.UpdateJoblogOtherEntryRequestDtoWrapper GetDefaultDataForUpdateJoblogOtherEntryInJoblogV1Facade() => throw new NotImplementedException();

    public CvPresentationV1Facade.UpdateEuresSelectionsRequestDtoWrapper GetDefaultDataForUpdateEuresCountrySelectionInCvPresentationV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.JoblogPersonsFilterRequestDtoWrapper GetDefaultDataForGetJoblogPersonsInJoblogV1Facade() => throw new NotImplementedException();

    public JoblogV1Facade.SetJobSearchEntryJobSearchStatusRequestDtoWrapper GetDefaultDataForSetJobSearchEntryJobSearchStatusInJoblogV1Facade() => throw new NotImplementedException();

    public JobSearch.DynamicTextV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInDynamicTextV1Facade()
    {
        throw new NotImplementedException();
    }

    public JobSearch.DynamicTextV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInDynamicTextV1Facade()
    {
        throw new NotImplementedException();
    }
}