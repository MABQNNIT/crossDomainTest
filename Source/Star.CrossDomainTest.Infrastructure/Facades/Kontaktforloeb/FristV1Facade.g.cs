#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.ClientApi.V1.Frist;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class FristV1Facade : ServiceFacadeBase<FristClient>
    {
        private readonly IKontaktforloebDefaultDataProvider _defaultDataProvider;
        private readonly IKontaktforloebEndpointProvider _endpointProvider;

        public FristV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKontaktforloebDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKontaktforloebEndpointProvider>();
        }

        public async Task<Guid> CreateFrist(CreateFristRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateFristAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateFrist(Action<CreateFristRequestDtoWrapper>? action = null)
        {
            CreateFristRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFristInFristV1Facade();
            action?.Invoke(input);
            CreateFristRequestDto body = input.Build();

            return await CreateFrist(body);
        }

        public class CreateFristRequestDtoWrapper
        {
             public DateTime? Fristaktiveringsdato { get; set; }
             public DateTime Fristdato { get; set; }
             public SamtaleTypeCodeList SamtaleType { get; set; }

             public CreateFristRequestDto Build()
             {
                 return new CreateFristRequestDto(Fristaktiveringsdato, Fristdato, SamtaleType);
             }
        }

        public async Task<Guid> CreateFrist(Guid fristId, CreateFristRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateFristAsync(fristId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateFrist(Guid fristId, Action<CreateFristRequestDtoWrapper>? action = null)
        {
            CreateFristRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFristInFristV1Facade();
            action?.Invoke(input);
            CreateFristRequestDto body = input.Build();

            return await CreateFrist(fristId, body);
        }

        public async Task<GetFristResponseDto> GetFrist()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFristAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetFristResponseDto> GetFrist(Guid fristId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFristAsync(fristId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetFristhistorikResponseDto> GetFristhistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFristhistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateFrist(Guid fristId, UpdateFristRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateFristAsync(fristId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateFrist(Guid fristId, Action<UpdateFristRequestDtoWrapper>? action = null)
        {
            UpdateFristRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateFristInFristV1Facade();
            action?.Invoke(input);
            UpdateFristRequestDto body = input.Build();

            await UpdateFrist(fristId, body);
        }

        public class UpdateFristRequestDtoWrapper
        {
             public DateTime? Fristaktiveringsdato { get; set; }
             public DateTime? Fristdato { get; set; }
             public FriststatusTypeCodeList? FriststatusType { get; set; }
             public string Berigtigelseskommentar { get; set; }

             public UpdateFristRequestDto Build()
             {
                 return new UpdateFristRequestDto(Berigtigelseskommentar, Fristaktiveringsdato, Fristdato, FriststatusType);
             }
        }

        protected override FristClient GetServiceClient(HttpClient httpClient) => new FristClient(httpClient);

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
