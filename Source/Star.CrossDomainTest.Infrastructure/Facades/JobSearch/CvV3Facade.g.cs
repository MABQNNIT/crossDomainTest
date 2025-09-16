#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.JobSearch.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.Foundation.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.ClientApi.V3.Cv;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvV3Facade : ServiceFacadeBase<CvClient>
    {
        private readonly IJobSearchDefaultDataProvider _defaultDataProvider;
        private readonly IJobSearchEndpointProvider _endpointProvider;

        public CvV3Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IJobSearchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IJobSearchEndpointProvider>();
        }

        public async Task<Guid> CreateAbility(CreateAbilityRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAbilityAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAbility(Action<CreateAbilityRequestDtoWrapper>? action = null)
        {
            CreateAbilityRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAbilityInCvV3Facade();
            action?.Invoke(input);
            CreateAbilityRequestDto body = input.Build();

            return await CreateAbility(body);
        }

        public class CreateAbilityRequestDtoWrapper
        {
             public string Description { get; set; }
             public AbilityScoreTypeCodeList AbilityScoreType { get; set; }

             public CreateAbilityRequestDto Build()
             {
                 return new CreateAbilityRequestDto(AbilityScoreType, Description);
             }
        }

        public async Task<Guid> CreateCertification(CreateCertificationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateCertificationAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateCertification(Action<CreateCertificationRequestDtoWrapper>? action = null)
        {
            CreateCertificationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateCertificationInCvV3Facade();
            action?.Invoke(input);
            CreateCertificationRequestDto body = input.Build();

            return await CreateCertification(body);
        }

        public class CreateCertificationRequestDtoWrapper
        {
             public string CertificationTitle { get; set; }
             public int? CertificationTypeId { get; set; }
             public string CertificationDescription { get; set; }
             public DateTime? ValidTo { get; set; }

             public CreateCertificationRequestDto Build()
             {
                 return new CreateCertificationRequestDto(CertificationDescription, CertificationTitle, CertificationTypeId, ValidTo);
             }
        }

        public async Task<Guid> CreateCourse(CreateCourseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateCourseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateCourse(Action<CreateCourseRequestDtoWrapper>? action = null)
        {
            CreateCourseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateCourseInCvV3Facade();
            action?.Invoke(input);
            CreateCourseRequestDto body = input.Build();

            return await CreateCourse(body);
        }

        public class CreateCourseRequestDtoWrapper
        {
             public string Title { get; set; }
             public string Description { get; set; }
             public int? LengthInDays { get; set; }
             public DateTime End { get; set; }
             public int? CourseTypeId { get; set; }

             public CreateCourseRequestDto Build()
             {
                 return new CreateCourseRequestDto(CourseTypeId, Description, End, LengthInDays, Title);
             }
        }

        public async Task<Guid> CreateCv()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateCvAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<Guid> CreateCvReference(CreateCvReferenceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateCvReferenceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateCvReference(Action<CreateCvReferenceRequestDtoWrapper>? action = null)
        {
            CreateCvReferenceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateCvReferenceInCvV3Facade();
            action?.Invoke(input);
            CreateCvReferenceRequestDto body = input.Build();

            return await CreateCvReference(body);
        }

        public class CreateCvReferenceRequestDtoWrapper
        {
             public string CvReferenceTitle { get; set; }
             public Uri CvReferenceUrl { get; set; }

             public CreateCvReferenceRequestDto Build()
             {
                 return new CreateCvReferenceRequestDto(CvReferenceTitle, CvReferenceUrl);
             }
        }

        public async Task<Guid> CreateDriversLicense(CreateDriversLicenseDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateDriversLicenseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateDriversLicense(Action<CreateDriversLicenseDtoWrapper>? action = null)
        {
            CreateDriversLicenseDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateDriversLicenseInCvV3Facade();
            action?.Invoke(input);
            CreateDriversLicenseDto body = input.Build();

            return await CreateDriversLicense(body);
        }

        public class CreateDriversLicenseDtoWrapper
        {
             public DriverLicenseTypeCodeList DriverLicenseType { get; set; }

             public CreateDriversLicenseDto Build()
             {
                 return new CreateDriversLicenseDto(DriverLicenseType);
             }
        }

        public async Task<Guid> CreateDriversLicensesStatus()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateDriversLicensesStatusAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<Guid> CreateEducation(CreateEducationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateEducationAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateEducation(Action<CreateEducationRequestDtoWrapper>? action = null)
        {
            CreateEducationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEducationInCvV3Facade();
            action?.Invoke(input);
            CreateEducationRequestDto body = input.Build();

            return await CreateEducation(body);
        }

        public class CreateEducationRequestDtoWrapper
        {
             public string Title { get; set; }
             public string Description { get; set; }
             public string LocationName { get; set; }
             public DateTime? Start { get; set; }
             public DateTime? End { get; set; }
             public int? EducationTypeId { get; set; }
             public EducationLevelTypeCodeList EducationLevelType { get; set; }

             public CreateEducationRequestDto Build()
             {
                 return new CreateEducationRequestDto(Description, EducationLevelType, EducationTypeId, End, LocationName, Start, Title);
             }
        }

        public async Task<Guid> CreateEverydayLifeInfo(CreateEverydayLifeInfoRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateEverydayLifeInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateEverydayLifeInfo(Action<CreateEverydayLifeInfoRequestDtoWrapper>? action = null)
        {
            CreateEverydayLifeInfoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEverydayLifeInfoInCvV3Facade();
            action?.Invoke(input);
            CreateEverydayLifeInfoRequestDto body = input.Build();

            return await CreateEverydayLifeInfo(body);
        }

        public class CreateEverydayLifeInfoRequestDtoWrapper
        {
             public string Description { get; set; }

             public CreateEverydayLifeInfoRequestDto Build()
             {
                 return new CreateEverydayLifeInfoRequestDto(Description);
             }
        }

        public async Task<Guid> CreateItExperience(CreateItExperienceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateItExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateItExperience(Action<CreateItExperienceRequestDtoWrapper>? action = null)
        {
            CreateItExperienceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateItExperienceInCvV3Facade();
            action?.Invoke(input);
            CreateItExperienceRequestDto body = input.Build();

            return await CreateItExperience(body);
        }

        public class CreateItExperienceRequestDtoWrapper
        {
             public string Title { get; set; }
             public int? ItExperienceTypeId { get; set; }
             public ItExperienceSkillLevelTypeCodeList ItExperienceSkillLevelTypeId { get; set; }

             public CreateItExperienceRequestDto Build()
             {
                 return new CreateItExperienceRequestDto(ItExperienceSkillLevelTypeId, ItExperienceTypeId, Title);
             }
        }

        public async Task<Guid> CreateJobCondition(CreateJobConditionRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJobConditionAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateJobCondition(Action<CreateJobConditionRequestDtoWrapper>? action = null)
        {
            CreateJobConditionRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobConditionInCvV3Facade();
            action?.Invoke(input);
            CreateJobConditionRequestDto body = input.Build();

            return await CreateJobCondition(body);
        }

        public class CreateJobConditionRequestDtoWrapper
        {
             public JobConditionTypeCodeList JobConditionTypeId { get; set; }
             public int? PartTimeMinimumHours { get; set; }
             public int? PartTimeMaximumHours { get; set; }

             public CreateJobConditionRequestDto Build()
             {
                 return new CreateJobConditionRequestDto(JobConditionTypeId, PartTimeMaximumHours, PartTimeMinimumHours);
             }
        }

        public async Task<Guid> CreateMotivationForJob(CreateMotivationForJobRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateMotivationForJobAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateMotivationForJob(Action<CreateMotivationForJobRequestDtoWrapper>? action = null)
        {
            CreateMotivationForJobRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateMotivationForJobInCvV3Facade();
            action?.Invoke(input);
            CreateMotivationForJobRequestDto body = input.Build();

            return await CreateMotivationForJob(body);
        }

        public class CreateMotivationForJobRequestDtoWrapper
        {
             public string Description { get; set; }
             public string Employer { get; set; }
             public Boolean IsActive { get; set; }

             public CreateMotivationForJobRequestDto Build()
             {
                 return new CreateMotivationForJobRequestDto(Description, Employer, IsActive);
             }
        }

        public async Task<Guid> CreateOtherExperience(CreateOtherExperienceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateOtherExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateOtherExperience(Action<CreateOtherExperienceRequestDtoWrapper>? action = null)
        {
            CreateOtherExperienceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateOtherExperienceInCvV3Facade();
            action?.Invoke(input);
            CreateOtherExperienceRequestDto body = input.Build();

            return await CreateOtherExperience(body);
        }

        public class CreateOtherExperienceRequestDtoWrapper
        {
             public string Description { get; set; }

             public CreateOtherExperienceRequestDto Build()
             {
                 return new CreateOtherExperienceRequestDto(Description);
             }
        }

        public async Task<Guid> CreatePreviousJobExperience(CreatePreviousJobExperienceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePreviousJobExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreatePreviousJobExperience(Action<CreatePreviousJobExperienceRequestDtoWrapper>? action = null)
        {
            CreatePreviousJobExperienceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePreviousJobExperienceInCvV3Facade();
            action?.Invoke(input);
            CreatePreviousJobExperienceRequestDto body = input.Build();

            return await CreatePreviousJobExperience(body);
        }

        public class CreatePreviousJobExperienceRequestDtoWrapper
        {
             public string Title { get; set; }
             public string ConceptUriDa { get; set; }
             public Guid? AliasIdentifier { get; set; }
             public string Employer { get; set; }
             public string Description { get; set; }
             public string SkillsGained { get; set; }
             public DateTime Start { get; set; }
             public DateTime? End { get; set; }

             public CreatePreviousJobExperienceRequestDto Build()
             {
                 return new CreatePreviousJobExperienceRequestDto(AliasIdentifier, ConceptUriDa, Description, Employer, End, SkillsGained, Start, Title);
             }
        }

        public async Task<Guid> CreatePreviousJobExperienceStatus()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePreviousJobExperienceStatusAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<Guid> CreateProfessionalProfileInfo(CreateProfessionalProfileInfoRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateProfessionalProfileInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateProfessionalProfileInfo(Action<CreateProfessionalProfileInfoRequestDtoWrapper>? action = null)
        {
            CreateProfessionalProfileInfoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateProfessionalProfileInfoInCvV3Facade();
            action?.Invoke(input);
            CreateProfessionalProfileInfoRequestDto body = input.Build();

            return await CreateProfessionalProfileInfo(body);
        }

        public class CreateProfessionalProfileInfoRequestDtoWrapper
        {
             public string ProfessionalProfile { get; set; }

             public CreateProfessionalProfileInfoRequestDto Build()
             {
                 return new CreateProfessionalProfileInfoRequestDto(ProfessionalProfile);
             }
        }

        public async Task<Guid> CreateProfilePicture(CreateProfilePictureRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateProfilePictureAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateProfilePicture(Action<CreateProfilePictureRequestDtoWrapper>? action = null)
        {
            CreateProfilePictureRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateProfilePictureInCvV3Facade();
            action?.Invoke(input);
            CreateProfilePictureRequestDto body = input.Build();

            return await CreateProfilePicture(body);
        }

        public class CreateProfilePictureRequestDtoWrapper
        {
             public Byte[] PictureData { get; set; }

             public CreateProfilePictureRequestDto Build()
             {
                 return new CreateProfilePictureRequestDto(PictureData);
             }
        }

        public async Task<Guid> CreateQualification(CreateQualificationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateQualificationAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateQualification(Action<CreateQualificationRequestDtoWrapper>? action = null)
        {
            CreateQualificationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateQualificationInCvV3Facade();
            action?.Invoke(input);
            CreateQualificationRequestDto body = input.Build();

            return await CreateQualification(body);
        }

        public class CreateQualificationRequestDtoWrapper
        {
             public string Title { get; set; }
             public int? DiscoWebIdentifier { get; set; }

             public CreateQualificationRequestDto Build()
             {
                 return new CreateQualificationRequestDto(DiscoWebIdentifier, Title);
             }
        }

        public async Task<Guid> CreateSignLanguage(CreateSignLanguageRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateSignLanguageAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateSignLanguage(Action<CreateSignLanguageRequestDtoWrapper>? action = null)
        {
            CreateSignLanguageRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateSignLanguageInCvV3Facade();
            action?.Invoke(input);
            CreateSignLanguageRequestDto body = input.Build();

            return await CreateSignLanguage(body);
        }

        public class CreateSignLanguageRequestDtoWrapper
        {
             public SignLanguageTypeCodeList SignLanguageTypeId { get; set; }

             public CreateSignLanguageRequestDto Build()
             {
                 return new CreateSignLanguageRequestDto(SignLanguageTypeId);
             }
        }

        public async Task<Guid> CreateSpecialConsiderationsInfo(CreateSpecialConsiderationsInfoRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateSpecialConsiderationsInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateSpecialConsiderationsInfo(Action<CreateSpecialConsiderationsInfoRequestDtoWrapper>? action = null)
        {
            CreateSpecialConsiderationsInfoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateSpecialConsiderationsInfoInCvV3Facade();
            action?.Invoke(input);
            CreateSpecialConsiderationsInfoRequestDto body = input.Build();

            return await CreateSpecialConsiderationsInfo(body);
        }

        public class CreateSpecialConsiderationsInfoRequestDtoWrapper
        {
             public string Description { get; set; }

             public CreateSpecialConsiderationsInfoRequestDto Build()
             {
                 return new CreateSpecialConsiderationsInfoRequestDto(Description);
             }
        }

        public async Task<Guid> CreateSpokenLanguage(CreateSpokenLanguageRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateSpokenLanguageAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateSpokenLanguage(Action<CreateSpokenLanguageRequestDtoWrapper>? action = null)
        {
            CreateSpokenLanguageRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateSpokenLanguageInCvV3Facade();
            action?.Invoke(input);
            CreateSpokenLanguageRequestDto body = input.Build();

            return await CreateSpokenLanguage(body);
        }

        public class CreateSpokenLanguageRequestDtoWrapper
        {
             public int SpokenLanguageTypeId { get; set; }
             public LanguageSkillLevelTypeCodeList ReadingLanguageSkillLevelId { get; set; }
             public LanguageSkillLevelTypeCodeList SpeakingLanguageSkillLevelId { get; set; }
             public LanguageSkillLevelTypeCodeList WritingLanguageSkillLevelId { get; set; }
             public LanguageSkillLevelTypeCodeList UnderstandingLanguageSkillLevelId { get; set; }

             public CreateSpokenLanguageRequestDto Build()
             {
                 return new CreateSpokenLanguageRequestDto(ReadingLanguageSkillLevelId, SpeakingLanguageSkillLevelId, SpokenLanguageTypeId, UnderstandingLanguageSkillLevelId, WritingLanguageSkillLevelId);
             }
        }

        public async Task<Guid> CreateVolunteeringExperience(CreateVolunteeringExperienceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateVolunteeringExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateVolunteeringExperience(Action<CreateVolunteeringExperienceRequestDtoWrapper>? action = null)
        {
            CreateVolunteeringExperienceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateVolunteeringExperienceInCvV3Facade();
            action?.Invoke(input);
            CreateVolunteeringExperienceRequestDto body = input.Build();

            return await CreateVolunteeringExperience(body);
        }

        public class CreateVolunteeringExperienceRequestDtoWrapper
        {
             public string Title { get; set; }
             public string Place { get; set; }
             public string Description { get; set; }
             public DateTime VolunteeringExperienceStart { get; set; }
             public DateTime? VolunteeringExperienceEnd { get; set; }

             public CreateVolunteeringExperienceRequestDto Build()
             {
                 return new CreateVolunteeringExperienceRequestDto(Description, Place, Title, VolunteeringExperienceEnd, VolunteeringExperienceStart);
             }
        }

        public async Task DeleteAbility(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteAbilityAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteCertifications(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteCertificationsAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteCourse(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteCourseAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteCvReference(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteCvReferenceAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteDriversLicense(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteDriversLicenseAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteEducation(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteEducationAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteEverydayLifeInfo(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteEverydayLifeInfoAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteItExperience(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteItExperienceAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteJobCondition(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJobConditionAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteMotivationForJob(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteMotivationForJobAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteOtherExperience(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteOtherExperienceAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeletePreviousJobExperience(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeletePreviousJobExperienceAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteProfessionalProfileInfo(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteProfessionalProfileInfoAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteProfilePicture(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteProfilePictureAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteQualification(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteQualificationAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteSignLanguage(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteSignLanguageAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteSpecialConsiderationsInfo(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteSpecialConsiderationsInfoAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteSpokenLanguage(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteSpokenLanguageAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteVolunteeringExperience(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteVolunteeringExperienceAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetAbilitiesResponseDto> GetAbilities()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbilitiesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAbilityResponseDto> GetAbility(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAbilityAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCertificationResponseDto> GetCertification(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCertificationAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCertificationsResponseDto> GetCertifications()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCertificationsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCourseResponseDto> GetCourse(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCourseAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCoursesResponseDto> GetCourses()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCoursesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvResponseDto> GetCv()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvAsPdfResponseDto> GetCvAsPdf(Boolean? useNewStyle)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvAsPdfAsync(civilRegistrationIdentifier, useNewStyle, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvAsWordResponseDto> GetCvAsWord()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvAsWordAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvAvailabilityResponseDto> GetCvAvailability()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvAvailabilityAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvChangesResponseDto> GetCvChanges()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvChangesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvCoreResponseDto> GetCvCore()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvCoreAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvProfileResponseDto> GetCvProfile()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvProfileAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvReferenceResponseDto> GetCvReference(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvReferenceAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvReferencesResponseDto> GetCvReferences()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvReferencesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvRequirementResponseDto> GetCvRequirement()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvRequirementAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvStatusResponseDto> GetCvStatus()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvStatusAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<DriversLicenseInfoDto> GetDriversLicenseInfo()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetDriversLicenseInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEducationResponseDto> GetEducation(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEducationAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEducationsResponseDto> GetEducations()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEducationsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEverydayLifeInfoResponseDto> GetEverydayLifeInfo()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEverydayLifeInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetHistoricalCvResponseDto> GetHistoricalCv(DateTime? historicalDateTime)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHistoricalCvAsync(civilRegistrationIdentifier, historicalDateTime, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetHistoricalCvAsPdfResponseDto> GetHistoricalCvAsPdf(DateTime? historicalDateTime)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHistoricalCvAsPdfAsync(civilRegistrationIdentifier, historicalDateTime, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetItExperienceResponseDto> GetItExperience(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetItExperienceAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetItExperiencesResponseDto> GetItExperiences()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetItExperiencesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobConditionResponseDto> GetJobCondition(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobConditionAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobConditionsResponseDto> GetJobConditions()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobConditionsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<JobTargetInfoDto> GetJobTargets()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobTargetsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetLanguageSkillsInfoResponseDto> GetLanguageSkillsInfo()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLanguageSkillsInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetMotivationForJobResponseDto> GetMotivationForJob()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetMotivationForJobAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetOtherExperienceResponseDto> GetOtherExperience()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOtherExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPreviousJobExperienceResponseDto> GetPreviousJobExperience(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPreviousJobExperienceAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPreviousJobExperienceInfoResponseDto> GetPreviousJobExperienceInfo()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPreviousJobExperienceInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetProfessionalProfileInfoResponseDto> GetProfessionalProfileInfo()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetProfessionalProfileInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetProfilePictureResponseDto> GetProfilePicture()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetProfilePictureAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetQualificationResponseDto> GetQualification(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetQualificationAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetQualificationsResponseDto> GetQualifications()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetQualificationsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSignLanguagesResponseDto> GetSignLanguages()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSignLanguagesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSpecialConsiderationsInfoResponseDto> GetSpecialConsiderationsInfo()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpecialConsiderationsInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSpokenLanguageResponseDto> GetSpokenLanguage(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpokenLanguageAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSpokenLanguagesResponseDto> GetSpokenLanguages()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSpokenLanguagesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetVolunteeringExperienceResponseDto> GetVolunteeringExperience(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetVolunteeringExperienceAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetVolunteeringExperiencesResponseDto> GetVolunteeringExperiences()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetVolunteeringExperiencesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateAbility(UpdateAbilityRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAbilityAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAbility(Action<UpdateAbilityRequestDtoWrapper>? action = null)
        {
            UpdateAbilityRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAbilityInCvV3Facade();
            action?.Invoke(input);
            UpdateAbilityRequestDto body = input.Build();

            await UpdateAbility(body);
        }

        public class UpdateAbilityRequestDtoWrapper
        {
             public string Description { get; set; }
             public AbilityScoreTypeCodeList AbilityScoreType { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateAbilityRequestDto Build()
             {
                 return new UpdateAbilityRequestDto(AbilityScoreType, Description, ExternalIdentifier);
             }
        }

        public async Task UpdateCertifications(UpdateCertificationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCertificationsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCertifications(Action<UpdateCertificationRequestDtoWrapper>? action = null)
        {
            UpdateCertificationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCertificationsInCvV3Facade();
            action?.Invoke(input);
            UpdateCertificationRequestDto body = input.Build();

            await UpdateCertifications(body);
        }

        public class UpdateCertificationRequestDtoWrapper
        {
             public string CertificationTitle { get; set; }
             public int? CertificationTypeId { get; set; }
             public string CertificationDescription { get; set; }
             public DateTime? ValidTo { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateCertificationRequestDto Build()
             {
                 return new UpdateCertificationRequestDto(CertificationDescription, CertificationTitle, CertificationTypeId, ExternalIdentifier, ValidTo);
             }
        }

        public async Task UpdateCourse(UpdateCourseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCourseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCourse(Action<UpdateCourseRequestDtoWrapper>? action = null)
        {
            UpdateCourseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCourseInCvV3Facade();
            action?.Invoke(input);
            UpdateCourseRequestDto body = input.Build();

            await UpdateCourse(body);
        }

        public class UpdateCourseRequestDtoWrapper
        {
             public string Title { get; set; }
             public string Description { get; set; }
             public int? LengthInDays { get; set; }
             public DateTime End { get; set; }
             public int? CourseTypeId { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateCourseRequestDto Build()
             {
                 return new UpdateCourseRequestDto(CourseTypeId, Description, End, ExternalIdentifier, LengthInDays, Title);
             }
        }

        public async Task UpdateCvAvailability(UpdateCvAvailabilityRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCvAvailabilityAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCvAvailability(Action<UpdateCvAvailabilityRequestDtoWrapper>? action = null)
        {
            UpdateCvAvailabilityRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCvAvailabilityInCvV3Facade();
            action?.Invoke(input);
            UpdateCvAvailabilityRequestDto body = input.Build();

            await UpdateCvAvailability(body);
        }

        public class UpdateCvAvailabilityRequestDtoWrapper
        {
             public Guid ExternalIdentifier { get; set; }
             public CvAvailabilityTypeCodeList CvAvailabilityType { get; set; }

             public UpdateCvAvailabilityRequestDto Build()
             {
                 return new UpdateCvAvailabilityRequestDto(CvAvailabilityType, ExternalIdentifier);
             }
        }

        public async Task UpdateCvReference(UpdateCvReferenceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCvReferenceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCvReference(Action<UpdateCvReferenceRequestDtoWrapper>? action = null)
        {
            UpdateCvReferenceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCvReferenceInCvV3Facade();
            action?.Invoke(input);
            UpdateCvReferenceRequestDto body = input.Build();

            await UpdateCvReference(body);
        }

        public class UpdateCvReferenceRequestDtoWrapper
        {
             public string CvReferenceTitle { get; set; }
             public Uri CvReferenceUrl { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateCvReferenceRequestDto Build()
             {
                 return new UpdateCvReferenceRequestDto(CvReferenceTitle, CvReferenceUrl, ExternalIdentifier);
             }
        }

        public async Task UpdateEducation(UpdateEducationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateEducationAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateEducation(Action<UpdateEducationRequestDtoWrapper>? action = null)
        {
            UpdateEducationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateEducationInCvV3Facade();
            action?.Invoke(input);
            UpdateEducationRequestDto body = input.Build();

            await UpdateEducation(body);
        }

        public class UpdateEducationRequestDtoWrapper
        {
             public string Title { get; set; }
             public string Description { get; set; }
             public string LocationName { get; set; }
             public DateTime? Start { get; set; }
             public DateTime? End { get; set; }
             public int? EducationTypeId { get; set; }
             public EducationLevelTypeCodeList EducationLevelType { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateEducationRequestDto Build()
             {
                 return new UpdateEducationRequestDto(Description, EducationLevelType, EducationTypeId, End, ExternalIdentifier, LocationName, Start, Title);
             }
        }

        public async Task UpdateEverydayLifeInfo(UpdateEverydayLifeInfoRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateEverydayLifeInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateEverydayLifeInfo(Action<UpdateEverydayLifeInfoRequestDtoWrapper>? action = null)
        {
            UpdateEverydayLifeInfoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateEverydayLifeInfoInCvV3Facade();
            action?.Invoke(input);
            UpdateEverydayLifeInfoRequestDto body = input.Build();

            await UpdateEverydayLifeInfo(body);
        }

        public class UpdateEverydayLifeInfoRequestDtoWrapper
        {
             public string Description { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateEverydayLifeInfoRequestDto Build()
             {
                 return new UpdateEverydayLifeInfoRequestDto(Description, ExternalIdentifier);
             }
        }

        public async Task UpdateItExperience(UpdateItExperienceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateItExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateItExperience(Action<UpdateItExperienceRequestDtoWrapper>? action = null)
        {
            UpdateItExperienceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateItExperienceInCvV3Facade();
            action?.Invoke(input);
            UpdateItExperienceRequestDto body = input.Build();

            await UpdateItExperience(body);
        }

        public class UpdateItExperienceRequestDtoWrapper
        {
             public string Title { get; set; }
             public int? ItExperienceTypeId { get; set; }
             public ItExperienceSkillLevelTypeCodeList ItExperienceSkillLevelTypeId { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateItExperienceRequestDto Build()
             {
                 return new UpdateItExperienceRequestDto(ExternalIdentifier, ItExperienceSkillLevelTypeId, ItExperienceTypeId, Title);
             }
        }

        public async Task UpdateJobCondition(UpdateJobConditionRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobConditionAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobCondition(Action<UpdateJobConditionRequestDtoWrapper>? action = null)
        {
            UpdateJobConditionRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobConditionInCvV3Facade();
            action?.Invoke(input);
            UpdateJobConditionRequestDto body = input.Build();

            await UpdateJobCondition(body);
        }

        public class UpdateJobConditionRequestDtoWrapper
        {
             public JobConditionTypeCodeList JobConditionTypeId { get; set; }
             public int? PartTimeMinimumHours { get; set; }
             public int? PartTimeMaximumHours { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateJobConditionRequestDto Build()
             {
                 return new UpdateJobConditionRequestDto(ExternalIdentifier, JobConditionTypeId, PartTimeMaximumHours, PartTimeMinimumHours);
             }
        }

        public async Task UpdateMotivationForJob(UpdateMotivationForJobRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateMotivationForJobAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateMotivationForJob(Action<UpdateMotivationForJobRequestDtoWrapper>? action = null)
        {
            UpdateMotivationForJobRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateMotivationForJobInCvV3Facade();
            action?.Invoke(input);
            UpdateMotivationForJobRequestDto body = input.Build();

            await UpdateMotivationForJob(body);
        }

        public class UpdateMotivationForJobRequestDtoWrapper
        {
             public string Description { get; set; }
             public string Employer { get; set; }
             public Boolean IsActive { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateMotivationForJobRequestDto Build()
             {
                 return new UpdateMotivationForJobRequestDto(Description, Employer, ExternalIdentifier, IsActive);
             }
        }

        public async Task UpdateOtherExperience(UpdateOtherExperienceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateOtherExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateOtherExperience(Action<UpdateOtherExperienceRequestDtoWrapper>? action = null)
        {
            UpdateOtherExperienceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateOtherExperienceInCvV3Facade();
            action?.Invoke(input);
            UpdateOtherExperienceRequestDto body = input.Build();

            await UpdateOtherExperience(body);
        }

        public class UpdateOtherExperienceRequestDtoWrapper
        {
             public string Description { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateOtherExperienceRequestDto Build()
             {
                 return new UpdateOtherExperienceRequestDto(Description, ExternalIdentifier);
             }
        }

        public async Task<Guid> UpdatePreviousJobExperience(UpdatePreviousJobExperienceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.UpdatePreviousJobExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> UpdatePreviousJobExperience(Action<UpdatePreviousJobExperienceRequestDtoWrapper>? action = null)
        {
            UpdatePreviousJobExperienceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdatePreviousJobExperienceInCvV3Facade();
            action?.Invoke(input);
            UpdatePreviousJobExperienceRequestDto body = input.Build();

            return await UpdatePreviousJobExperience(body);
        }

        public class UpdatePreviousJobExperienceRequestDtoWrapper
        {
             public string Title { get; set; }
             public string ConceptUriDa { get; set; }
             public Guid? AliasIdentifier { get; set; }
             public string Employer { get; set; }
             public string Description { get; set; }
             public string SkillsGained { get; set; }
             public DateTime Start { get; set; }
             public DateTime? End { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdatePreviousJobExperienceRequestDto Build()
             {
                 return new UpdatePreviousJobExperienceRequestDto(AliasIdentifier, ConceptUriDa, Description, Employer, End, ExternalIdentifier, SkillsGained, Start, Title);
             }
        }

        public async Task UpdateProfessionalProfileInfo(UpdateProfessionalProfileInfoRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateProfessionalProfileInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateProfessionalProfileInfo(Action<UpdateProfessionalProfileInfoRequestDtoWrapper>? action = null)
        {
            UpdateProfessionalProfileInfoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateProfessionalProfileInfoInCvV3Facade();
            action?.Invoke(input);
            UpdateProfessionalProfileInfoRequestDto body = input.Build();

            await UpdateProfessionalProfileInfo(body);
        }

        public class UpdateProfessionalProfileInfoRequestDtoWrapper
        {
             public string ProfessionalProfile { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateProfessionalProfileInfoRequestDto Build()
             {
                 return new UpdateProfessionalProfileInfoRequestDto(ExternalIdentifier, ProfessionalProfile);
             }
        }

        public async Task UpdateProfilePicture(UpdateProfilePictureRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateProfilePictureAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateProfilePicture(Action<UpdateProfilePictureRequestDtoWrapper>? action = null)
        {
            UpdateProfilePictureRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateProfilePictureInCvV3Facade();
            action?.Invoke(input);
            UpdateProfilePictureRequestDto body = input.Build();

            await UpdateProfilePicture(body);
        }

        public class UpdateProfilePictureRequestDtoWrapper
        {
             public Byte[] PictureData { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateProfilePictureRequestDto Build()
             {
                 return new UpdateProfilePictureRequestDto(ExternalIdentifier, PictureData);
             }
        }

        public async Task UpdateQualification(UpdateQualificationRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateQualificationAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateQualification(Action<UpdateQualificationRequestDtoWrapper>? action = null)
        {
            UpdateQualificationRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateQualificationInCvV3Facade();
            action?.Invoke(input);
            UpdateQualificationRequestDto body = input.Build();

            await UpdateQualification(body);
        }

        public class UpdateQualificationRequestDtoWrapper
        {
             public string Title { get; set; }
             public int? DiscoWebIdentifier { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateQualificationRequestDto Build()
             {
                 return new UpdateQualificationRequestDto(DiscoWebIdentifier, ExternalIdentifier, Title);
             }
        }

        public async Task UpdateSpecialConsiderationsInfo(UpdateSpecialConsiderationsInfoRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateSpecialConsiderationsInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateSpecialConsiderationsInfo(Action<UpdateSpecialConsiderationsInfoRequestDtoWrapper>? action = null)
        {
            UpdateSpecialConsiderationsInfoRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateSpecialConsiderationsInfoInCvV3Facade();
            action?.Invoke(input);
            UpdateSpecialConsiderationsInfoRequestDto body = input.Build();

            await UpdateSpecialConsiderationsInfo(body);
        }

        public class UpdateSpecialConsiderationsInfoRequestDtoWrapper
        {
             public string Description { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateSpecialConsiderationsInfoRequestDto Build()
             {
                 return new UpdateSpecialConsiderationsInfoRequestDto(Description, ExternalIdentifier);
             }
        }

        public async Task UpdateSpokenLanguage(UpdateSpokenLanguageRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateSpokenLanguageAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateSpokenLanguage(Action<UpdateSpokenLanguageRequestDtoWrapper>? action = null)
        {
            UpdateSpokenLanguageRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateSpokenLanguageInCvV3Facade();
            action?.Invoke(input);
            UpdateSpokenLanguageRequestDto body = input.Build();

            await UpdateSpokenLanguage(body);
        }

        public class UpdateSpokenLanguageRequestDtoWrapper
        {
             public int SpokenLanguageTypeId { get; set; }
             public LanguageSkillLevelTypeCodeList ReadingLanguageSkillLevelId { get; set; }
             public LanguageSkillLevelTypeCodeList SpeakingLanguageSkillLevelId { get; set; }
             public LanguageSkillLevelTypeCodeList WritingLanguageSkillLevelId { get; set; }
             public LanguageSkillLevelTypeCodeList UnderstandingLanguageSkillLevelId { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateSpokenLanguageRequestDto Build()
             {
                 return new UpdateSpokenLanguageRequestDto(ExternalIdentifier, ReadingLanguageSkillLevelId, SpeakingLanguageSkillLevelId, SpokenLanguageTypeId, UnderstandingLanguageSkillLevelId, WritingLanguageSkillLevelId);
             }
        }

        public async Task UpdateVolunteeringExperience(UpdateVolunteeringExperienceRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateVolunteeringExperienceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateVolunteeringExperience(Action<UpdateVolunteeringExperienceRequestDtoWrapper>? action = null)
        {
            UpdateVolunteeringExperienceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateVolunteeringExperienceInCvV3Facade();
            action?.Invoke(input);
            UpdateVolunteeringExperienceRequestDto body = input.Build();

            await UpdateVolunteeringExperience(body);
        }

        public class UpdateVolunteeringExperienceRequestDtoWrapper
        {
             public string Title { get; set; }
             public string Place { get; set; }
             public string Description { get; set; }
             public DateTime VolunteeringExperienceStart { get; set; }
             public DateTime? VolunteeringExperienceEnd { get; set; }
             public Guid ExternalIdentifier { get; set; }

             public UpdateVolunteeringExperienceRequestDto Build()
             {
                 return new UpdateVolunteeringExperienceRequestDto(Description, ExternalIdentifier, Place, Title, VolunteeringExperienceEnd, VolunteeringExperienceStart);
             }
        }

        protected override CvClient GetServiceClient(HttpClient httpClient) => new CvClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto(securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
