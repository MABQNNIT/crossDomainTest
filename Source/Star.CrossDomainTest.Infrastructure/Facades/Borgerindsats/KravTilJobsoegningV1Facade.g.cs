#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.ClientApi.V1.KravTilJobsoegning;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class KravTilJobsoegningV1Facade : ServiceFacadeBase<KravTilJobsoegningClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public KravTilJobsoegningV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task<Guid> CreateKravTilJobsoegning(CreateKravTilJobsoegningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateKravTilJobsoegningAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateKravTilJobsoegning(Action<CreateKravTilJobsoegningRequestDtoWrapper>? action = null)
        {
            CreateKravTilJobsoegningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateKravTilJobsoegningInKravTilJobsoegningV1Facade();
            action?.Invoke(input);
            CreateKravTilJobsoegningRequestDto body = input.Build();

            return await CreateKravTilJobsoegning(body);
        }

        public class CreateKravTilJobsoegningRequestDtoWrapper
        {
             public AnsvarligMyndighedDto AnsvarligMyndighed { get; set; }
             public ICollection<CreateSkalSoegeSomDto> SkalSoegeSom { get; set; }
             public ICollection<CreateGeografiskOmraadeDto> GeografiskOmraader { get; set; }
             public string YderligeKrav { get; set; }

             public CreateKravTilJobsoegningRequestDto Build()
             {
                 return new CreateKravTilJobsoegningRequestDto(AnsvarligMyndighed, GeografiskOmraader, SkalSoegeSom, YderligeKrav);
             }
        }

        public async Task DeleteKravTilJobsoegning(Guid kravTilJobsoegningId, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteKravTilJobsoegningAsync(civilRegistrationIdentifier, kravTilJobsoegningId, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetKravTilJobsoegningResponseDto> GetKravTilJobsoegning(Guid kravTilJobsoegningId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetKravTilJobsoegningAsync(civilRegistrationIdentifier, kravTilJobsoegningId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetKravTilJobsoegningHistorikResponseDto> GetKravTilJobsoegningHistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetKravTilJobsoegningHistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetKravTilJobsoegningResponseDto> GetSenesteKravTilJobsoegning()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSenesteKravTilJobsoegningAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override KravTilJobsoegningClient GetServiceClient(HttpClient httpClient) => new KravTilJobsoegningClient(httpClient);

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
