#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerkommunikation.ClientApi.Shared;
using Star.Borgerkommunikation.ClientApi.V1.Gaesteadgang;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class GaesteadgangV1Facade : ServiceFacadeBase<GaesteadgangClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public GaesteadgangV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task<Guid> CreateGaesteadgang(CreateGaesteadgangRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateGaesteadgangAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateGaesteadgang(Action<CreateGaesteadgangRequestDtoWrapper>? action = null)
        {
            CreateGaesteadgangRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateGaesteadgangInGaesteadgangV1Facade();
            action?.Invoke(input);
            CreateGaesteadgangRequestDto body = input.Build();

            return await CreateGaesteadgang(body);
        }

        public class CreateGaesteadgangRequestDtoWrapper
        {
             public string Gaesteadgangskommentar { get; set; }

             public CreateGaesteadgangRequestDto Build()
             {
                 return new CreateGaesteadgangRequestDto(Gaesteadgangskommentar);
             }
        }

        public async Task<Guid> CreateGaesteadgangLegacy(CreateGaesteadgangLegacyRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateGaesteadgangLegacyAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateGaesteadgangLegacy(Action<CreateGaesteadgangLegacyRequestDtoWrapper>? action = null)
        {
            CreateGaesteadgangLegacyRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateGaesteadgangLegacyInGaesteadgangV1Facade();
            action?.Invoke(input);
            CreateGaesteadgangLegacyRequestDto body = input.Build();

            return await CreateGaesteadgangLegacy(body);
        }

        public class CreateGaesteadgangLegacyRequestDtoWrapper
        {
             public string Gaesteadgangskommentar { get; set; }
             public string AktivOrganisationKode { get; set; }
             public OrganisationTypeCodeList AktivOrganisationType { get; set; }

             public CreateGaesteadgangLegacyRequestDto Build()
             {
                 return new CreateGaesteadgangLegacyRequestDto(AktivOrganisationKode, AktivOrganisationType, Gaesteadgangskommentar);
             }
        }

        public async Task<ICollection<GaesteadgangDto>> GetGaesteadgange()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetGaesteadgangeAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override GaesteadgangClient GetServiceClient(HttpClient httpClient) => new GaesteadgangClient(httpClient);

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
