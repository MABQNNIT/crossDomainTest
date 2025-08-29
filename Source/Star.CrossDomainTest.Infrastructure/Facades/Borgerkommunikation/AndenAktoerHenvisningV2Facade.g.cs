#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerkommunikation.ClientApi.Shared;
using Star.Borgerkommunikation.ClientApi.V2.AndenAktoerHenvisning;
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
    public partial class AndenAktoerHenvisningV2Facade : ServiceFacadeBase<AndenAktoerHenvisningClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public AndenAktoerHenvisningV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task AfslutHenvisning(Guid henvisningsId, AfslutHenvisningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.AfslutHenvisningAsync(civilRegistrationIdentifier, henvisningsId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task AfslutHenvisning(Guid henvisningsId, Action<AfslutHenvisningRequestDtoWrapper>? action = null)
        {
            AfslutHenvisningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForAfslutHenvisningInAndenAktoerHenvisningV2Facade();
            action?.Invoke(input);
            AfslutHenvisningRequestDto body = input.Build();

            await AfslutHenvisning(henvisningsId, body);
        }

        public class AfslutHenvisningRequestDtoWrapper
        {
             public string Kommentar { get; set; }

             public AfslutHenvisningRequestDto Build()
             {
                 return new AfslutHenvisningRequestDto(Kommentar);
             }
        }

        public async Task<Guid> CreateHenvisning(CreateHenvisningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateHenvisningAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateHenvisning(Action<CreateHenvisningRequestDtoWrapper>? action = null)
        {
            CreateHenvisningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateHenvisningInAndenAktoerHenvisningV2Facade();
            action?.Invoke(input);
            CreateHenvisningRequestDto body = input.Build();

            return await CreateHenvisning(body);
        }

        public class CreateHenvisningRequestDtoWrapper
        {
             public Guid? EksternSystemAftaleId { get; set; }
             public string CvrEnhedsid { get; set; }
             public string PNummer { get; set; }
             public DateTime StartDato { get; set; }
             public DateTime SlutDato { get; set; }

             public CreateHenvisningRequestDto Build()
             {
                 return new CreateHenvisningRequestDto(CvrEnhedsid, EksternSystemAftaleId, PNummer, SlutDato, StartDato);
             }
        }

        public async Task<Guid> CreateHenvisningMedIdentifier(Guid henvisningsId, CreateHenvisningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateHenvisningMedIdentifierAsync(civilRegistrationIdentifier, henvisningsId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateHenvisningMedIdentifier(Guid henvisningsId, Action<CreateHenvisningRequestDtoWrapper>? action = null)
        {
            CreateHenvisningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateHenvisningMedIdentifierInAndenAktoerHenvisningV2Facade();
            action?.Invoke(input);
            CreateHenvisningRequestDto body = input.Build();

            return await CreateHenvisningMedIdentifier(henvisningsId, body);
        }

        public async Task<GetHenvisningResponseDto> GetAndenAktoerHenvisninger()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAndenAktoerHenvisningerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetHenvisningHistorikResponseDto> GetAndenAktoerHistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAndenAktoerHistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetHenvisningerResponseDto> GetHenvisningerForJobcenter(int? jobcenterkode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHenvisningerForJobcenterAsync(jobcenterkode, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobcentreResponseDto> GetJobcentre(string cvrEnhedsid, string pNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobcentreAsync(cvrEnhedsid, pNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task SkiftAndenAktoer(SkiftAndenAktoerRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SkiftAndenAktoerAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SkiftAndenAktoer(Action<SkiftAndenAktoerRequestDtoWrapper>? action = null)
        {
            SkiftAndenAktoerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSkiftAndenAktoerInAndenAktoerHenvisningV2Facade();
            action?.Invoke(input);
            SkiftAndenAktoerRequestDto body = input.Build();

            await SkiftAndenAktoer(body);
        }

        public class SkiftAndenAktoerRequestDtoWrapper
        {
             public ICollection<SkiftAndenAktoerHenvisningDto> Henvisninger { get; set; }

             public SkiftAndenAktoerRequestDto Build()
             {
                 return new SkiftAndenAktoerRequestDto(Henvisninger);
             }
        }

        public async Task UpdateHenvisning(Guid henvisningsId, UpdateHenvisningRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateHenvisningAsync(civilRegistrationIdentifier, henvisningsId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateHenvisning(Guid henvisningsId, Action<UpdateHenvisningRequestDtoWrapper>? action = null)
        {
            UpdateHenvisningRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateHenvisningInAndenAktoerHenvisningV2Facade();
            action?.Invoke(input);
            UpdateHenvisningRequestDto body = input.Build();

            await UpdateHenvisning(henvisningsId, body);
        }

        public class UpdateHenvisningRequestDtoWrapper
        {
             public Guid? EksternSystemAftaleId { get; set; }
             public DateTime StartDato { get; set; }
             public DateTime SlutDato { get; set; }
             public string Kommentar { get; set; }

             public UpdateHenvisningRequestDto Build()
             {
                 return new UpdateHenvisningRequestDto(EksternSystemAftaleId, Kommentar, SlutDato, StartDato);
             }
        }

        protected override AndenAktoerHenvisningClient GetServiceClient(HttpClient httpClient) => new AndenAktoerHenvisningClient(httpClient);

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
