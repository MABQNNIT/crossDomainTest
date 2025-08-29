#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Besked;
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
    public partial class BeskedV1Facade : ServiceFacadeBase<BeskedClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public BeskedV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task GenafsendWebservicebeskeder(GenafsendWebservicebeskederRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.GenafsendWebservicebeskederAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task GenafsendWebservicebeskeder(Action<GenafsendWebservicebeskederRequestDtoWrapper>? action = null)
        {
            GenafsendWebservicebeskederRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGenafsendWebservicebeskederInBeskedV1Facade();
            action?.Invoke(input);
            GenafsendWebservicebeskederRequestDto body = input.Build();

            await GenafsendWebservicebeskeder(body);
        }

        public class GenafsendWebservicebeskederRequestDtoWrapper
        {
             public EntityTypeCodeList? EntitetType { get; set; }
             public DateTime Starttidspunkt { get; set; }
             public DateTime? Sluttidspunkt { get; set; }
             public OrganisationTypeCodeList OrganisationType { get; set; }
             public string OrganisationKode { get; set; }
             public Guid SystemIdentifier { get; set; }

             public GenafsendWebservicebeskederRequestDto Build()
             {
                 return new GenafsendWebservicebeskederRequestDto(EntitetType, OrganisationKode, OrganisationType, Sluttidspunkt, Starttidspunkt, SystemIdentifier);
             }
        }

        public async Task<GetBeskederResponseDto> GetBeskeder(DateTime? startTidspunkt, DateTime? slutTidspunkt, EntityTypeCodeList? entitetstype, int? sidenummer, int? sideStoerrelse)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBeskederAsync(civilRegistrationIdentifier, startTidspunkt, slutTidspunkt, entitetstype, sidenummer, sideStoerrelse, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetBlockedMessagesResponseDto> GetBlokeredeBeskeder(Guid abonnerendeSystemIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBlokeredeBeskederAsync(abonnerendeSystemIdentifier, activeOrganisation, requestUserMetadata));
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
