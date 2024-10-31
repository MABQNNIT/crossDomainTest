#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerkommunikation.ClientApi.Shared;
using Star.Borgerkommunikation.ClientApi.V1.BorgerFlytte;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerFlytteV1Facade : ServiceFacadeBase<BorgerFlytteClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public BorgerFlytteV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task CreateFraflytningsbekraeftelse(CreateFraflytningsbekraeftelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateFraflytningsbekraeftelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateFraflytningsbekraeftelse(Action<CreateFraflytningsbekraeftelseRequestDtoWrapper>? action = null)
        {
            CreateFraflytningsbekraeftelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFraflytningsbekraeftelseInBorgerFlytteV1Facade();
            action?.Invoke(input);
            CreateFraflytningsbekraeftelseRequestDto body = input.Build();

            await CreateFraflytningsbekraeftelse(body);
        }

        public class CreateFraflytningsbekraeftelseRequestDtoWrapper
        {
             public Guid BorgerflytningId { get; set; }

             public CreateFraflytningsbekraeftelseRequestDto Build()
             {
                 return new CreateFraflytningsbekraeftelseRequestDto(BorgerflytningId);
             }
        }

        public async Task CreateTilflytningsbekraeftelse(CreateTilflytningsbekraeftelseRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateTilflytningsbekraeftelseAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateTilflytningsbekraeftelse(Action<CreateTilflytningsbekraeftelseRequestDtoWrapper>? action = null)
        {
            CreateTilflytningsbekraeftelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateTilflytningsbekraeftelseInBorgerFlytteV1Facade();
            action?.Invoke(input);
            CreateTilflytningsbekraeftelseRequestDto body = input.Build();

            await CreateTilflytningsbekraeftelse(body);
        }

        public class CreateTilflytningsbekraeftelseRequestDtoWrapper
        {
             public Guid BorgerflytningId { get; set; }

             public CreateTilflytningsbekraeftelseRequestDto Build()
             {
                 return new CreateTilflytningsbekraeftelseRequestDto(BorgerflytningId);
             }
        }

        protected override BorgerFlytteClient GetServiceClient(HttpClient httpClient) => new BorgerFlytteClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.ImpersonatedAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.ImpersonatedAuthority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.CallingAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.CallingAuthority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Caller.CallerType, securityContext.Caller.Email, securityContext.Caller.Identifier, securityContext.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
