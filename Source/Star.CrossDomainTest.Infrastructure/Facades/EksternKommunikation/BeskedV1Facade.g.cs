#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Besked;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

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
             public EntityTypeCodeList? BeskedTypeId { get; set; }
             public DateTime Starttidspunkt { get; set; }
             public DateTime? Sluttidspunkt { get; set; }
             public OrganisationTypeCodeList OrganisationType { get; set; }
             public string OrganisationKode { get; set; }
             public Guid SystemIdentifier { get; set; }

             public GenafsendWebservicebeskederRequestDto Build()
             {
                 return new GenafsendWebservicebeskederRequestDto(BeskedTypeId, OrganisationKode, OrganisationType, Sluttidspunkt, Starttidspunkt, SystemIdentifier);
             }
        }

        public async Task<GetBeskederResponseDto> GetBeskeder(GetBeskederRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBeskederAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetBeskederResponseDto> GetBeskeder(Action<GetBeskederRequestDtoWrapper>? action = null)
        {
            GetBeskederRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetBeskederInBeskedV1Facade();
            action?.Invoke(input);
            GetBeskederRequestDto body = input.Build();

            return await GetBeskeder(body);
        }

        public class GetBeskederRequestDtoWrapper
        {
             public DateTime? StartTidspunkt { get; set; }
             public DateTime? SlutTidspunkt { get; set; }
             public int? BeskedtypeId { get; set; }

             public GetBeskederRequestDto Build()
             {
                 return new GetBeskederRequestDto(BeskedtypeId, SlutTidspunkt, StartTidspunkt);
             }
        }

        protected override BeskedClient GetServiceClient(HttpClient httpClient) => new BeskedClient(httpClient);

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
