#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V2.Besked;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BeskedV2Facade : ServiceFacadeBase<BeskedClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public BeskedV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task<GetBlockedMessagesResponseDto> GetBlockedMessages(Guid abonnerendeSystemIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBlockedMessagesAsync(abonnerendeSystemIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetDistributedMessagesResponseDto> GetMessages(DateTime? startTidspunkt, DateTime? slutTidspunkt, int? entitetstype, int? sidenummer, int? sideStoerrelse)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetMessagesAsync(civilRegistrationIdentifier, startTidspunkt, slutTidspunkt, entitetstype, sidenummer, sideStoerrelse, activeOrganisation, requestUserMetadata));
        }

        public async Task ResendMessages(ResendMessagesRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ResendMessagesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task ResendMessages(Action<ResendMessagesRequestDtoWrapper>? action = null)
        {
            ResendMessagesRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForResendMessagesInBeskedV2Facade();
            action?.Invoke(input);
            ResendMessagesRequestDto body = input.Build();

            await ResendMessages(body);
        }

        public class ResendMessagesRequestDtoWrapper
        {
             public int? EntityType { get; set; }
             public DateTime StartDateTime { get; set; }
             public DateTime? EndDateTime { get; set; }
             public OrganisationTypeCodeList OrganisationType { get; set; }
             public string OrganisationCode { get; set; }
             public Guid SystemIdentifier { get; set; }

             public ResendMessagesRequestDto Build()
             {
                 return new ResendMessagesRequestDto(EntityType, OrganisationCode, OrganisationType, EndDateTime, StartDateTime, SystemIdentifier);
             }
        }

        protected override BeskedClient GetServiceClient(HttpClient httpClient) => new BeskedClient(httpClient);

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
