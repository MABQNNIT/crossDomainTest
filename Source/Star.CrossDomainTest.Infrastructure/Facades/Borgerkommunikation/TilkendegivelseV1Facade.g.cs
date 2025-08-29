#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerkommunikation.ClientApi.Shared;
using Star.Borgerkommunikation.ClientApi.V1.Tilkendegivelse;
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
    public partial class TilkendegivelseV1Facade : ServiceFacadeBase<TilkendegivelseClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public TilkendegivelseV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task<Guid> CreateTilkendegivelse(CreateTilkendegivelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateTilkendegivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateTilkendegivelse(Action<CreateTilkendegivelseRequestDtoWrapper>? action = null)
        {
            CreateTilkendegivelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateTilkendegivelseInTilkendegivelseV1Facade();
            action?.Invoke(input);
            CreateTilkendegivelseRequestDto body = input.Build();

            return await CreateTilkendegivelse(body);
        }

        public class CreateTilkendegivelseRequestDtoWrapper
        {
             public Guid? TilkendegivelseIdentifier { get; set; }
             public int TilkendegivelseType { get; set; }
             public DateTime StartTidspunkt { get; set; }
             public DateTime? SlutTidspunkt { get; set; }

             public CreateTilkendegivelseRequestDto Build()
             {
                 return new CreateTilkendegivelseRequestDto(SlutTidspunkt, StartTidspunkt, TilkendegivelseIdentifier, TilkendegivelseType);
             }
        }

        public async Task<GetTilkendegivelseResponseDto> GetTilkendegivelse(DateTime? startTidspunkt, DateTime? slutTidspunkt)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTilkendegivelseAsync(civilRegistrationIdentifier, startTidspunkt, slutTidspunkt, activeOrganisation, requestUserMetadata));
        }

        protected override TilkendegivelseClient GetServiceClient(HttpClient httpClient) => new TilkendegivelseClient(httpClient);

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
