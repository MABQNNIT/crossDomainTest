#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerkommunikation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.ClientApi.V1.CitizenDeletionRequest;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CitizenDeletionRequestV1Facade : ServiceFacadeBase<CitizenDeletionRequestClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public CitizenDeletionRequestV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task<Guid> CreateDeleteRequest(SletteanmodningStatusTypeCodeList sletteanmodningsType)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateDeleteRequestAsync(civilRegistrationIdentifier, sletteanmodningsType, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<ICollection<CitizenDeletionRequestDto>> GetAllDeleteRequests(Boolean fetchOnlyUnapproved, Boolean? fetchOrderCreateAscending, int? fetchOffset, int? fetchRowCount)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAllDeleteRequestsAsync(fetchOnlyUnapproved, fetchOrderCreateAscending, fetchOffset, fetchRowCount, activeOrganisation, requestUserMetadata));
        }

        public async Task<ICollection<CitizenDeletionRequestDto>> GetCitizenDeleteRequests()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCitizenDeleteRequestsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateDeleteRequest(Guid deleteRequestId, UpdateCitizenDeletionRequestRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateDeleteRequestAsync(civilRegistrationIdentifier, deleteRequestId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateDeleteRequest(Guid deleteRequestId, Action<UpdateCitizenDeletionRequestRequestDtoWrapper>? action = null)
        {
            UpdateCitizenDeletionRequestRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateDeleteRequestInCitizenDeletionRequestV1Facade();
            action?.Invoke(input);
            UpdateCitizenDeletionRequestRequestDto body = input.Build();

            await UpdateDeleteRequest(deleteRequestId, body);
        }

        public class UpdateCitizenDeletionRequestRequestDtoWrapper
        {
             public string RequestDeleteComment { get; set; }
             public SletteanmodningStatusTypeCodeList SletteanmodningStatus { get; set; }

             public UpdateCitizenDeletionRequestRequestDto Build()
             {
                 return new UpdateCitizenDeletionRequestRequestDto(RequestDeleteComment, SletteanmodningStatus);
             }
        }

        protected override CitizenDeletionRequestClient GetServiceClient(HttpClient httpClient) => new CitizenDeletionRequestClient(httpClient);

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
