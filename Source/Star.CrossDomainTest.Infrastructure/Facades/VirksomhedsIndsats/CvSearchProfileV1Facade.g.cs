#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.CvSearchProfile;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvSearchProfileV1Facade : ServiceFacadeBase<CvSearchProfileClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public CvSearchProfileV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<CreateCvSearchProfileResponseDto> CreateCvSearchProfile(CreateCvSearchProfileRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateCvSearchProfileAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateCvSearchProfileResponseDto> CreateCvSearchProfile(Action<CreateCvSearchProfileRequestDtoWrapper>? action = null)
        {
            CreateCvSearchProfileRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateCvSearchProfileInCvSearchProfileV1Facade();
            action?.Invoke(input);
            CreateCvSearchProfileRequestDto body = input.Build();

            return await CreateCvSearchProfile(body);
        }

        public class CreateCvSearchProfileRequestDtoWrapper
        {
             public CvSearchProfileSetDto CvSearchProfile { get; set; }
             public Guid? Id { get; set; }

             public CreateCvSearchProfileRequestDto Build()
             {
                 return new CreateCvSearchProfileRequestDto(CvSearchProfile, Id);
             }
        }

        public async Task DeleteCvSearchProfile(Guid externalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteCvSearchProfileAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetCvSearchProfileResponseDto> GetCvSearchProfile(Guid externalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvSearchProfileAsync(externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvSearchProfilesResponseDto> GetCvSearchProfiles(Guid contactPersonId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvSearchProfilesAsync(contactPersonId, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateCvSearchProfile(Guid externalIdentifier, UpdateCvSearchProfileRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCvSearchProfileAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCvSearchProfile(Guid externalIdentifier, Action<UpdateCvSearchProfileRequestDtoWrapper>? action = null)
        {
            UpdateCvSearchProfileRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCvSearchProfileInCvSearchProfileV1Facade();
            action?.Invoke(input);
            UpdateCvSearchProfileRequestDto body = input.Build();

            await UpdateCvSearchProfile(externalIdentifier, body);
        }

        public class UpdateCvSearchProfileRequestDtoWrapper
        {
             public CvSearchProfileSetDto CvSearchProfile { get; set; }

             public UpdateCvSearchProfileRequestDto Build()
             {
                 return new UpdateCvSearchProfileRequestDto(CvSearchProfile);
             }
        }

        public async Task UpdateCvSearchProfileLatestUsageDateTime(Guid externalIdentifier, UpdateCvSearchProfileLatestUsageDateTimeRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCvSearchProfileLatestUsageDateTimeAsync(externalIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCvSearchProfileLatestUsageDateTime(Guid externalIdentifier, Action<UpdateCvSearchProfileLatestUsageDateTimeRequestDtoWrapper>? action = null)
        {
            UpdateCvSearchProfileLatestUsageDateTimeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCvSearchProfileLatestUsageDateTimeInCvSearchProfileV1Facade();
            action?.Invoke(input);
            UpdateCvSearchProfileLatestUsageDateTimeRequestDto body = input.Build();

            await UpdateCvSearchProfileLatestUsageDateTime(externalIdentifier, body);
        }

        public class UpdateCvSearchProfileLatestUsageDateTimeRequestDtoWrapper
        {
             public Guid ContactPersonId { get; set; }

             public UpdateCvSearchProfileLatestUsageDateTimeRequestDto Build()
             {
                 return new UpdateCvSearchProfileLatestUsageDateTimeRequestDto(ContactPersonId);
             }
        }

        protected override CvSearchProfileClient GetServiceClient(HttpClient httpClient) => new CvSearchProfileClient(httpClient);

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
