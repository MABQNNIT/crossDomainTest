#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VisiteringOgStatus.ClientApi.Shared;
using Star.VisiteringOgStatus.ClientApi.V1.Aktivitetstillaeg;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AktivitetstillaegV1Facade : ServiceFacadeBase<AktivitetstillaegClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public AktivitetstillaegV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateAktivitetstillaeg(CreateAktivitetstillaegRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAktivitetstillaegAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAktivitetstillaeg(Action<CreateAktivitetstillaegRequestDtoWrapper>? action = null)
        {
            CreateAktivitetstillaegRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAktivitetstillaegInAktivitetstillaegV1Facade();
            action?.Invoke(input);
            CreateAktivitetstillaegRequestDto body = input.Build();

            return await CreateAktivitetstillaeg(body);
        }

        public class CreateAktivitetstillaegRequestDtoWrapper
        {
             public Boolean AnmodningOmAktivitetstillaeg { get; set; }
             public DateTime Haendelsesdato { get; set; }

             public CreateAktivitetstillaegRequestDto Build()
             {
                 return new CreateAktivitetstillaegRequestDto(AnmodningOmAktivitetstillaeg, Haendelsesdato);
             }
        }

        public async Task<GetAktivitetstillaegResponseDto> GetAktivitetstillaeg()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAktivitetstillaegAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAktivitetstillaegHistorikResponseDto> GetAktivitetstillaegHistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAktivitetstillaegHistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateAktivitetstillaeg(Guid aktivitetstillaegId, UpdateAktivitetstillaegRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAktivitetstillaegAsync(civilRegistrationIdentifier, aktivitetstillaegId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAktivitetstillaeg(Guid aktivitetstillaegId, Action<UpdateAktivitetstillaegRequestDtoWrapper>? action = null)
        {
            UpdateAktivitetstillaegRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAktivitetstillaegInAktivitetstillaegV1Facade();
            action?.Invoke(input);
            UpdateAktivitetstillaegRequestDto body = input.Build();

            await UpdateAktivitetstillaeg(aktivitetstillaegId, body);
        }

        public class UpdateAktivitetstillaegRequestDtoWrapper
        {
             public Boolean AnmodningOmAktivitetstillaeg { get; set; }
             public DateTime Haendelsesdato { get; set; }
             public DateTime? Slutdato { get; set; }
             public string Berigtigelseskommentar { get; set; }

             public UpdateAktivitetstillaegRequestDto Build()
             {
                 return new UpdateAktivitetstillaegRequestDto(AnmodningOmAktivitetstillaeg, Berigtigelseskommentar, Haendelsesdato, Slutdato);
             }
        }

        protected override AktivitetstillaegClient GetServiceClient(HttpClient httpClient) => new AktivitetstillaegClient(httpClient);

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
