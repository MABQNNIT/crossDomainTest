#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerkommunikation.ClientApi.Shared;
using Star.Borgerkommunikation.ClientApi.V1.PersonGroupProject;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonGroupProjectV1Facade : ServiceFacadeBase<PersonGroupProjectClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public PersonGroupProjectV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task CreateGroupProjectParticipatingAuthorities(Guid persongruppeprojektIdentifier, CreateGroupProjectParticipatingAuthoritiesRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateGroupProjectParticipatingAuthoritiesAsync(persongruppeprojektIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateGroupProjectParticipatingAuthorities(Guid persongruppeprojektIdentifier, Action<CreateGroupProjectParticipatingAuthoritiesRequestDtoWrapper>? action = null)
        {
            CreateGroupProjectParticipatingAuthoritiesRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateGroupProjectParticipatingAuthoritiesInPersonGroupProjectV1Facade();
            action?.Invoke(input);
            CreateGroupProjectParticipatingAuthoritiesRequestDto body = input.Build();

            await CreateGroupProjectParticipatingAuthorities(persongruppeprojektIdentifier, body);
        }

        public class CreateGroupProjectParticipatingAuthoritiesRequestDtoWrapper
        {
             public ICollection<ProjectGroupAuthorityDto> ParticipatingAuthorities { get; set; }

             public CreateGroupProjectParticipatingAuthoritiesRequestDto Build()
             {
                 return new CreateGroupProjectParticipatingAuthoritiesRequestDto(ParticipatingAuthorities);
             }
        }

        public async Task<Guid> CreatePersonGroupMarking(CreatePersonGroupMarkingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePersonGroupMarkingAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreatePersonGroupMarking(Action<CreatePersonGroupMarkingRequestDtoWrapper>? action = null)
        {
            CreatePersonGroupMarkingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePersonGroupMarkingInPersonGroupProjectV1Facade();
            action?.Invoke(input);
            CreatePersonGroupMarkingRequestDto body = input.Build();

            return await CreatePersonGroupMarking(body);
        }

        public class CreatePersonGroupMarkingRequestDtoWrapper
        {
             public DateTime PersonGroupMarkingStartTime { get; set; }
             public DateTime? PersonGroupMarkingEndTime { get; set; }
             public Guid PersonGroupProjectIdentifier { get; set; }

             public CreatePersonGroupMarkingRequestDto Build()
             {
                 return new CreatePersonGroupMarkingRequestDto(PersonGroupMarkingEndTime, PersonGroupMarkingStartTime, PersonGroupProjectIdentifier);
             }
        }

        public async Task<Guid> CreatePersonGroupProject(CreatePersonGroupProjectRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePersonGroupProjectAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreatePersonGroupProject(Action<CreatePersonGroupProjectRequestDtoWrapper>? action = null)
        {
            CreatePersonGroupProjectRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePersonGroupProjectInPersonGroupProjectV1Facade();
            action?.Invoke(input);
            CreatePersonGroupProjectRequestDto body = input.Build();

            return await CreatePersonGroupProject(body);
        }

        public class CreatePersonGroupProjectRequestDtoWrapper
        {
             public CreatePersonGroupProjectDto PersonGroupProjectDto { get; set; }

             public CreatePersonGroupProjectRequestDto Build()
             {
                 return new CreatePersonGroupProjectRequestDto(PersonGroupProjectDto);
             }
        }

        public async Task DeleteGroupProjectParticipatingAuthority(Guid persongruppeprojektIdentifier, DeleteGroupProjectParticipatingAuthorityRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteGroupProjectParticipatingAuthorityAsync(persongruppeprojektIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteGroupProjectParticipatingAuthority(Guid persongruppeprojektIdentifier, Action<DeleteGroupProjectParticipatingAuthorityRequestDtoWrapper>? action = null)
        {
            DeleteGroupProjectParticipatingAuthorityRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteGroupProjectParticipatingAuthorityInPersonGroupProjectV1Facade();
            action?.Invoke(input);
            DeleteGroupProjectParticipatingAuthorityRequestDto body = input.Build();

            await DeleteGroupProjectParticipatingAuthority(persongruppeprojektIdentifier, body);
        }

        public class DeleteGroupProjectParticipatingAuthorityRequestDtoWrapper
        {
             public ProjectGroupAuthorityDto ParticipatingAuthority { get; set; }

             public DeleteGroupProjectParticipatingAuthorityRequestDto Build()
             {
                 return new DeleteGroupProjectParticipatingAuthorityRequestDto(ParticipatingAuthority);
             }
        }

        public async Task DeletePersonGroupMarking(Guid persongruppemarkeringIdentifier, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeletePersonGroupMarkingAsync(civilRegistrationIdentifier, persongruppemarkeringIdentifier, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeletePersonGroupProject(Guid persongruppeprojektIdentifier, string berigtigelseskommentar)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeletePersonGroupProjectAsync(persongruppeprojektIdentifier, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetPersonGroupMarkingResponseDto> GetPersonGroupMarking(Guid persongruppemarkeringIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonGroupMarkingAsync(persongruppemarkeringIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPersonGroupMarkingHistoryResponseDto> GetPersonGroupMarkingHistory()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonGroupMarkingHistoryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPersonGroupMarkingsResponseDto> GetPersonGroupMarkings()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonGroupMarkingsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSinglePersonGroupProjectResponseDto> GetPersonGroupProject(Guid persongruppeprojektIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonGroupProjectAsync(persongruppeprojektIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPersonGroupProjectMarkingsResponseDto> GetPersonGroupProjectMarkings(Guid persongruppeprojektIdentifier, GetPersonGroupProjectMarkingRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonGroupProjectMarkingsAsync(persongruppeprojektIdentifier, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetPersonGroupProjectMarkingsResponseDto> GetPersonGroupProjectMarkings(Guid persongruppeprojektIdentifier, Action<GetPersonGroupProjectMarkingRequestDtoWrapper>? action = null)
        {
            GetPersonGroupProjectMarkingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetPersonGroupProjectMarkingsInPersonGroupProjectV1Facade();
            action?.Invoke(input);
            GetPersonGroupProjectMarkingRequestDto body = input.Build();

            return await GetPersonGroupProjectMarkings(persongruppeprojektIdentifier, body);
        }

        public class GetPersonGroupProjectMarkingRequestDtoWrapper
        {
             public DateTime? StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public string RegisteringCaseworkerIdentifier { get; set; }

             public GetPersonGroupProjectMarkingRequestDto Build()
             {
                 return new GetPersonGroupProjectMarkingRequestDto(RegisteringCaseworkerIdentifier, EndDate, StartDate);
             }
        }

        public async Task<GetPersonGroupProjectsResponseDto> GetPersonGroupProjects(PersonGroupProjectTypeCodeList? personGroupProjectType)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonGroupProjectsAsync(personGroupProjectType, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdatePersonGroupMarking(Guid persongruppemarkeringIdentifier, UpdatePersonGroupMarkingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdatePersonGroupMarkingAsync(civilRegistrationIdentifier, persongruppemarkeringIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdatePersonGroupMarking(Guid persongruppemarkeringIdentifier, Action<UpdatePersonGroupMarkingRequestDtoWrapper>? action = null)
        {
            UpdatePersonGroupMarkingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdatePersonGroupMarkingInPersonGroupProjectV1Facade();
            action?.Invoke(input);
            UpdatePersonGroupMarkingRequestDto body = input.Build();

            await UpdatePersonGroupMarking(persongruppemarkeringIdentifier, body);
        }

        public class UpdatePersonGroupMarkingRequestDtoWrapper
        {
             public DateTime PersonGroupMarkingStartTime { get; set; }
             public DateTime? PersonGroupMarkingEndTime { get; set; }
             public string CorrectionComment { get; set; }

             public UpdatePersonGroupMarkingRequestDto Build()
             {
                 return new UpdatePersonGroupMarkingRequestDto(CorrectionComment, PersonGroupMarkingEndTime, PersonGroupMarkingStartTime);
             }
        }

        public async Task UpdatePersonGroupProject(Guid persongruppeprojektIdentifier, UpdatePersonGroupProjectRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdatePersonGroupProjectAsync(persongruppeprojektIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdatePersonGroupProject(Guid persongruppeprojektIdentifier, Action<UpdatePersonGroupProjectRequestDtoWrapper>? action = null)
        {
            UpdatePersonGroupProjectRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdatePersonGroupProjectInPersonGroupProjectV1Facade();
            action?.Invoke(input);
            UpdatePersonGroupProjectRequestDto body = input.Build();

            await UpdatePersonGroupProject(persongruppeprojektIdentifier, body);
        }

        public class UpdatePersonGroupProjectRequestDtoWrapper
        {
             public PersonGroupProjectDto PersonGroupProjectDto { get; set; }
             public string CorrectionComment { get; set; }

             public UpdatePersonGroupProjectRequestDto Build()
             {
                 return new UpdatePersonGroupProjectRequestDto(CorrectionComment, PersonGroupProjectDto);
             }
        }

        protected override PersonGroupProjectClient GetServiceClient(HttpClient httpClient) => new PersonGroupProjectClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
