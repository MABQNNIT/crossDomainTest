#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Rehabiliteringsindstilling;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class RehabiliteringsindstillingV1Facade : ServiceFacadeBase<RehabiliteringsindstillingClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public RehabiliteringsindstillingV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task<Guid> CreateRehabiliteringsindstilling(CreateRehabiliteringsindstillingDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateRehabiliteringsindstillingAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateRehabiliteringsindstilling(Action<CreateRehabiliteringsindstillingDtoWrapper>? action = null)
        {
            CreateRehabiliteringsindstillingDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade();
            action?.Invoke(input);
            CreateRehabiliteringsindstillingDto body = input.Build();

            return await CreateRehabiliteringsindstilling(body);
        }

        public class CreateRehabiliteringsindstillingDtoWrapper
        {
             public RehabiliteringsindstillingResultatTypeCodeList RehabiliteringsindstillingResultatType { get; set; }
             public DateTime Indstillingsdato { get; set; }
             public int? VarighedIMaaneder { get; set; }
             public string Formaal { get; set; }

             public CreateRehabiliteringsindstillingDto Build()
             {
                 return new CreateRehabiliteringsindstillingDto(Formaal, Indstillingsdato, RehabiliteringsindstillingResultatType, VarighedIMaaneder);
             }
        }

        public async Task<Guid> CreateRehabiliteringsindstillingMedId(Guid rehabiliteringsindstillingId, CreateRehabiliteringsindstillingDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateRehabiliteringsindstillingMedIdAsync(civilRegistrationIdentifier, rehabiliteringsindstillingId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateRehabiliteringsindstillingMedId(Guid rehabiliteringsindstillingId, Action<CreateRehabiliteringsindstillingDtoWrapper>? action = null)
        {
            CreateRehabiliteringsindstillingDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateRehabiliteringsindstillingMedIdInRehabiliteringsindstillingV1Facade();
            action?.Invoke(input);
            CreateRehabiliteringsindstillingDto body = input.Build();

            return await CreateRehabiliteringsindstillingMedId(rehabiliteringsindstillingId, body);
        }

        public async Task<GetRehabiliteringsindstillingResponseDto> GetRehabiliteringsindstilling(Guid rehabiliteringsindstillingId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetRehabiliteringsindstillingAsync(civilRegistrationIdentifier, rehabiliteringsindstillingId, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateRehabiliteringsindstilling(Guid rehabiliteringsindstillingId, UpdateRehabiliteringsindstillingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateRehabiliteringsindstillingAsync(civilRegistrationIdentifier, rehabiliteringsindstillingId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateRehabiliteringsindstilling(Guid rehabiliteringsindstillingId, Action<UpdateRehabiliteringsindstillingRequestDtoWrapper>? action = null)
        {
            UpdateRehabiliteringsindstillingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade();
            action?.Invoke(input);
            UpdateRehabiliteringsindstillingRequestDto body = input.Build();

            await UpdateRehabiliteringsindstilling(rehabiliteringsindstillingId, body);
        }

        public class UpdateRehabiliteringsindstillingRequestDtoWrapper
        {
             public RehabiliteringsindstillingResultatTypeCodeList RehabiliteringsindstillingResultatType { get; set; }
             public DateTime Indstillingsdato { get; set; }
             public int? VarighedIMaaneder { get; set; }
             public string Formaal { get; set; }
             public string Berigtigelseskommentar { get; set; }

             public UpdateRehabiliteringsindstillingRequestDto Build()
             {
                 return new UpdateRehabiliteringsindstillingRequestDto(Berigtigelseskommentar, Formaal, Indstillingsdato, RehabiliteringsindstillingResultatType, VarighedIMaaneder);
             }
        }

        protected override RehabiliteringsindstillingClient GetServiceClient(HttpClient httpClient) => new RehabiliteringsindstillingClient(httpClient);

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
