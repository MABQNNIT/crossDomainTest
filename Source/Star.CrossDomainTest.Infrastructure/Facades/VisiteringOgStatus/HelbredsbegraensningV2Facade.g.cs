#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VisiteringOgStatus.ClientApi.Shared;
using Star.VisiteringOgStatus.ClientApi.V2.Helbredsbegraensning;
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
    public partial class HelbredsbegraensningV2Facade : ServiceFacadeBase<HelbredsbegraensningClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public HelbredsbegraensningV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateHelbredsbegraensning(CreateHelbredsbegraensningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateHelbredsbegraensningAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateHelbredsbegraensning(Action<CreateHelbredsbegraensningRequestDtoWrapper>? action = null)
        {
            CreateHelbredsbegraensningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateHelbredsbegraensningInHelbredsbegraensningV2Facade();
            action?.Invoke(input);
            CreateHelbredsbegraensningRequestDto body = input.Build();

            return await CreateHelbredsbegraensning(body);
        }

        public class CreateHelbredsbegraensningRequestDtoWrapper
        {
             public string BeskrivelseAfHelbredsbegraensning { get; set; }
             public string BeskrivelseAfIkkeMuligeOpgaver { get; set; }
             public Boolean DokumentationForHelbredsbegrasening { get; set; }
             public DateTime Startdato { get; set; }
             public DateTime? Slutdato { get; set; }

             public CreateHelbredsbegraensningRequestDto Build()
             {
                 return new CreateHelbredsbegraensningRequestDto(BeskrivelseAfHelbredsbegraensning, BeskrivelseAfIkkeMuligeOpgaver, DokumentationForHelbredsbegrasening, Slutdato, Startdato);
             }
        }

        public async Task DeleteHelbredsbegraensning(Guid helbredsbegraensningId, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteHelbredsbegraensningAsync(civilRegistrationIdentifier, helbredsbegraensningId, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetHelbredsbegraensningResponseDto> GetHelbredsbegraensning(Guid helbredsbegraensningId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHelbredsbegraensningAsync(civilRegistrationIdentifier, helbredsbegraensningId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetHelbredsbegraensningResponseDto> GetHelbredsbegraensninger()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHelbredsbegraensningerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetHelbredsbegraensningHistorikResponseDto> GetHistoriskeHelbredsbegraensninger()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHistoriskeHelbredsbegraensningerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateHelbredsbegraensning(Guid helbredsbegraensningId, UpdateHelbredsbegraensningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateHelbredsbegraensningAsync(civilRegistrationIdentifier, helbredsbegraensningId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateHelbredsbegraensning(Guid helbredsbegraensningId, Action<UpdateHelbredsbegraensningRequestDtoWrapper>? action = null)
        {
            UpdateHelbredsbegraensningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateHelbredsbegraensningInHelbredsbegraensningV2Facade();
            action?.Invoke(input);
            UpdateHelbredsbegraensningRequestDto body = input.Build();

            await UpdateHelbredsbegraensning(helbredsbegraensningId, body);
        }

        public class UpdateHelbredsbegraensningRequestDtoWrapper
        {
             public string BeskrivelseAfHelbredsbegraensning { get; set; }
             public string BeskrivelseAfIkkeMuligeOpgaver { get; set; }
             public Boolean DokumentationForHelbredsbegrasening { get; set; }
             public DateTime Startdato { get; set; }
             public DateTime? Slutdato { get; set; }
             public string Berigtigelseskommentar { get; set; }

             public UpdateHelbredsbegraensningRequestDto Build()
             {
                 return new UpdateHelbredsbegraensningRequestDto(Berigtigelseskommentar, BeskrivelseAfHelbredsbegraensning, BeskrivelseAfIkkeMuligeOpgaver, DokumentationForHelbredsbegrasening, Slutdato, Startdato);
             }
        }

        protected override HelbredsbegraensningClient GetServiceClient(HttpClient httpClient) => new HelbredsbegraensningClient(httpClient);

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
