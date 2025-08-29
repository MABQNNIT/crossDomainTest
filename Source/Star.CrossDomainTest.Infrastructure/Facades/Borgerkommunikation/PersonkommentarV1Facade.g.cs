#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerkommunikation.ClientApi.Shared;
using Star.Borgerkommunikation.ClientApi.V1.Personkommentar;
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
    public partial class PersonkommentarV1Facade : ServiceFacadeBase<PersonkommentarClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public PersonkommentarV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task<Guid> CreatePersonkommentar(CreatePersonkommentarRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreatePersonkommentarAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreatePersonkommentar(Action<CreatePersonkommentarRequestDtoWrapper>? action = null)
        {
            CreatePersonkommentarRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePersonkommentarInPersonkommentarV1Facade();
            action?.Invoke(input);
            CreatePersonkommentarRequestDto body = input.Build();

            return await CreatePersonkommentar(body);
        }

        public class CreatePersonkommentarRequestDtoWrapper
        {
             public string Kommentar { get; set; }

             public CreatePersonkommentarRequestDto Build()
             {
                 return new CreatePersonkommentarRequestDto(Kommentar);
             }
        }

        public async Task DeletePersonkommentar(Guid personkommentarId, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeletePersonkommentarAsync(civilRegistrationIdentifier, personkommentarId, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeletePersonkommentarLegacy(Guid personkommentarId, string berigtigelseskommentar)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeletePersonkommentarLegacyAsync(personkommentarId, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetPersonCommentsResponseDto> GetPersonComment(Guid personKommentarId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonCommentAsync(personKommentarId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPersonCommentsResponseDto> GetPersonComments()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonCommentsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPersonkommentarHistorikResponseDto> GetPersonkommentarerHistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonkommentarerHistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdatePersonkommentar(Guid personkommentarId, UpdatePersonkommentarRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdatePersonkommentarAsync(civilRegistrationIdentifier, personkommentarId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdatePersonkommentar(Guid personkommentarId, Action<UpdatePersonkommentarRequestDtoWrapper>? action = null)
        {
            UpdatePersonkommentarRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdatePersonkommentarInPersonkommentarV1Facade();
            action?.Invoke(input);
            UpdatePersonkommentarRequestDto body = input.Build();

            await UpdatePersonkommentar(personkommentarId, body);
        }

        public class UpdatePersonkommentarRequestDtoWrapper
        {
             public string Kommentar { get; set; }
             public string Berigtigelseskommentar { get; set; }

             public UpdatePersonkommentarRequestDto Build()
             {
                 return new UpdatePersonkommentarRequestDto(Berigtigelseskommentar, Kommentar);
             }
        }

        public async Task UpdatePersonkommentarLegacy(Guid personkommentarId, UpdatePersonkommentarRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdatePersonkommentarLegacyAsync(personkommentarId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdatePersonkommentarLegacy(Guid personkommentarId, Action<UpdatePersonkommentarRequestDtoWrapper>? action = null)
        {
            UpdatePersonkommentarRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdatePersonkommentarLegacyInPersonkommentarV1Facade();
            action?.Invoke(input);
            UpdatePersonkommentarRequestDto body = input.Build();

            await UpdatePersonkommentarLegacy(personkommentarId, body);
        }

        protected override PersonkommentarClient GetServiceClient(HttpClient httpClient) => new PersonkommentarClient(httpClient);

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
