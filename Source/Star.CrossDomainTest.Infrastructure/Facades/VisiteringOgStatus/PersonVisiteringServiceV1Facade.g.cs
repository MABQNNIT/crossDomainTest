#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VisiteringOgStatus.ClientApi.Shared;
using Star.VisiteringOgStatus.ClientApi.V1.PersonVisiteringService;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonVisiteringServiceV1Facade : ServiceFacadeBase<PersonVisiteringServiceClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public PersonVisiteringServiceV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateKontaktgruppe(CreateKontaktgruppeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateKontaktgruppeAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateKontaktgruppe(Action<CreateKontaktgruppeRequestDtoWrapper>? action = null)
        {
            CreateKontaktgruppeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateKontaktgruppeInPersonVisiteringServiceV1Facade();
            action?.Invoke(input);
            CreateKontaktgruppeRequestDto body = input.Build();

            return await CreateKontaktgruppe(body);
        }

        public class CreateKontaktgruppeRequestDtoWrapper
        {
             public ContactGroupTypeCodeList KontaktgruppeType { get; set; }
             public DateTime Startdato { get; set; }
             public DateTime? Slutdato { get; set; }
             public DateTime KontaktgruppeHaendelsesdato { get; set; }
             public IDictionary<string, Object> AdditionalProperties { get; set; }

             public CreateKontaktgruppeRequestDto Build()
             {
                 return new CreateKontaktgruppeRequestDto(KontaktgruppeHaendelsesdato, KontaktgruppeType, Slutdato, Startdato);
             }
        }

        public async Task<GetKontaktgrupperResponseDto> GetKontaktgrupper()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetKontaktgrupperAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override PersonVisiteringServiceClient GetServiceClient(HttpClient httpClient) => new PersonVisiteringServiceClient(httpClient);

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
