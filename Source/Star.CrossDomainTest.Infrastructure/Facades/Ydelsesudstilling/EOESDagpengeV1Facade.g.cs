#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Virksomhedsindsats.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.ClientApi.V1.EOESDagpenge;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EOESDagpengeV1Facade : ServiceFacadeBase<EOESDagpengeClient>
    {
        private readonly IYdelsesudstillingDefaultDataProvider _defaultDataProvider;
        private readonly IYdelsesudstillingEndpointProvider _endpointProvider;

        public EOESDagpengeV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IYdelsesudstillingDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IYdelsesudstillingEndpointProvider>();
        }

        public async Task<Guid> CreateEOESDagpengeperiode(CreateEOESDagpengeperiodeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateEOESDagpengeperiodeAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateEOESDagpengeperiode(Action<CreateEOESDagpengeperiodeRequestDtoWrapper>? action = null)
        {
            CreateEOESDagpengeperiodeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEOESDagpengeperiodeInEOESDagpengeV1Facade();
            action?.Invoke(input);
            CreateEOESDagpengeperiodeRequestDto body = input.Build();

            return await CreateEOESDagpengeperiode(body);
        }

        public class CreateEOESDagpengeperiodeRequestDtoWrapper
        {
             public Guid? EoesDagpengeperiodeId { get; set; }
             public LandeIdentifikationsTypeCodeList UdbetalingslandType { get; set; }
             public DateTime Startdato { get; set; }
             public DateTime Slutdato { get; set; }

             public CreateEOESDagpengeperiodeRequestDto Build()
             {
                 return new CreateEOESDagpengeperiodeRequestDto(EoesDagpengeperiodeId, Slutdato, Startdato, UdbetalingslandType);
             }
        }

        public async Task DeleteEOESDagpengeperiode(Guid eoesDagpengeperiodeId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteEOESDagpengeperiodeAsync(civilRegistrationIdentifier, eoesDagpengeperiodeId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetEOESDagpengeperiodeResponseDto> GetEOESDagpengeperiode(Guid eoesDagpengeperiodeId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEOESDagpengeperiodeAsync(civilRegistrationIdentifier, eoesDagpengeperiodeId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEOESDagpengeperiodeResponseDto> GetEOESDagpengeperioder()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEOESDagpengeperioderAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateEOESDagpengeperiode(Guid eoesDagpengeperiodeId, UpdateEOESDagpengeperiodeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateEOESDagpengeperiodeAsync(civilRegistrationIdentifier, eoesDagpengeperiodeId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateEOESDagpengeperiode(Guid eoesDagpengeperiodeId, Action<UpdateEOESDagpengeperiodeRequestDtoWrapper>? action = null)
        {
            UpdateEOESDagpengeperiodeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateEOESDagpengeperiodeInEOESDagpengeV1Facade();
            action?.Invoke(input);
            UpdateEOESDagpengeperiodeRequestDto body = input.Build();

            await UpdateEOESDagpengeperiode(eoesDagpengeperiodeId, body);
        }

        public class UpdateEOESDagpengeperiodeRequestDtoWrapper
        {
             public DateTime Afbrydelsesdato { get; set; }
             public EOESAfbrydelsesaarsagTypeCodeList EoesAfbrydelsesaarsagType { get; set; }

             public UpdateEOESDagpengeperiodeRequestDto Build()
             {
                 return new UpdateEOESDagpengeperiodeRequestDto(Afbrydelsesdato, EoesAfbrydelsesaarsagType);
             }
        }

        protected override EOESDagpengeClient GetServiceClient(HttpClient httpClient) => new EOESDagpengeClient(httpClient);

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
