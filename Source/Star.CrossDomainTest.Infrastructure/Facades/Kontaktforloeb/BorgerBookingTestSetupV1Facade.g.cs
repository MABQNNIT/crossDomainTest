#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Kontaktforloeb.ClientApi.Shared;
using Star.Kontaktforloeb.ClientApi.V1.BorgerBookingTestSetup;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerBookingTestSetupV1Facade : ServiceFacadeBase<BorgerBookingTestSetupClient>
    {
        private readonly IKontaktforloebDefaultDataProvider _defaultDataProvider;
        private readonly IKontaktforloebEndpointProvider _endpointProvider;

        public BorgerBookingTestSetupV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKontaktforloebDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKontaktforloebEndpointProvider>();
        }

        public async Task CreateMockBorgerBookingServiceForJobcenter(int jobcenterkode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateMockBorgerBookingServiceForJobcenterAsync(jobcenterkode, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task CreateTestMoede(CreateTestMoedeRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateTestMoedeAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateTestMoede(Action<CreateTestMoedeRequestDtoWrapper>? action = null)
        {
            CreateTestMoedeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateTestMoedeInBorgerBookingTestSetupV1Facade();
            action?.Invoke(input);
            CreateTestMoedeRequestDto body = input.Build();

            await CreateTestMoede(body);
        }

        public class CreateTestMoedeRequestDtoWrapper
        {
             public string Jobcenterkode { get; set; }
             public SamtaleTypeCodeList SamtaleType { get; set; }
             public Boolean BorgerKanVaelgeSagsbehandler { get; set; }
             public Boolean OmbookingMulig { get; set; }
             public Boolean AflysningMulig { get; set; }
             public Boolean PersonligtFremmoede { get; set; }
             public Boolean TelefoniskMoede { get; set; }
             public DateTime FoersteMoedetid { get; set; }
             public DateTime SidsteMoedetid { get; set; }
             public string Moedetitel { get; set; }
             public string Moedebeskrivelse { get; set; }
             public int? Fejlkode { get; set; }
             public string FejlendeMetode { get; set; }
             public Boolean DigitaltMoede { get; set; }
             public int AntalSlots { get; set; }
             public int AntalPladserPrSlot { get; set; }
             public int AntalSagsbehandlerePrSlot { get; set; }

             public CreateTestMoedeRequestDto Build()
             {
                 return new CreateTestMoedeRequestDto(AflysningMulig, AntalPladserPrSlot, AntalSagsbehandlerePrSlot, AntalSlots, BorgerKanVaelgeSagsbehandler, DigitaltMoede, FejlendeMetode, Fejlkode, FoersteMoedetid, Jobcenterkode, Moedebeskrivelse, Moedetitel, OmbookingMulig, PersonligtFremmoede, SamtaleType, SidsteMoedetid, TelefoniskMoede);
             }
        }

        public async Task DeleteMockBorgerBookingServiceForJobcenter(int jobcenterkode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteMockBorgerBookingServiceForJobcenterAsync(jobcenterkode, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteMoede(Guid moedetilbudId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteMoedeAsync(moedetilbudId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetMoedeResponseDto> GetMoeder(int jobcenterkode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetMoederAsync(jobcenterkode, activeOrganisation, requestUserMetadata));
        }

        public async Task ResetDatabase()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ResetDatabaseAsync(activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task UpdateTestMoede(Guid moedetilbudId, UpdateTestMoedeRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateTestMoedeAsync(moedetilbudId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateTestMoede(Guid moedetilbudId, Action<UpdateTestMoedeRequestDtoWrapper>? action = null)
        {
            UpdateTestMoedeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateTestMoedeInBorgerBookingTestSetupV1Facade();
            action?.Invoke(input);
            UpdateTestMoedeRequestDto body = input.Build();

            await UpdateTestMoede(moedetilbudId, body);
        }

        public class UpdateTestMoedeRequestDtoWrapper
        {
             public string Jobcenterkode { get; set; }
             public SamtaleTypeCodeList SamtaleType { get; set; }
             public Boolean BorgerKanVaelgeSagsbehandler { get; set; }
             public Boolean OmbookingMulig { get; set; }
             public Boolean AflysningMulig { get; set; }
             public Boolean PersonligtFremmoede { get; set; }
             public Boolean TelefoniskMoede { get; set; }
             public DateTime FoersteMoedetid { get; set; }
             public DateTime SidsteMoedetid { get; set; }
             public string Moedetitel { get; set; }
             public string Moedebeskrivelse { get; set; }
             public int? Fejlkode { get; set; }
             public string FejlendeMetode { get; set; }
             public Boolean DigitaltMoede { get; set; }
             public int AntalSlots { get; set; }
             public int AntalPladserPrSlot { get; set; }
             public int AntalSagsbehandlerePrSlot { get; set; }

             public UpdateTestMoedeRequestDto Build()
             {
                 return new UpdateTestMoedeRequestDto(AflysningMulig, AntalPladserPrSlot, AntalSagsbehandlerePrSlot, AntalSlots, BorgerKanVaelgeSagsbehandler, DigitaltMoede, FejlendeMetode, Fejlkode, FoersteMoedetid, Jobcenterkode, Moedebeskrivelse, Moedetitel, OmbookingMulig, PersonligtFremmoede, SamtaleType, SidsteMoedetid, TelefoniskMoede);
             }
        }

        protected override BorgerBookingTestSetupClient GetServiceClient(HttpClient httpClient) => new BorgerBookingTestSetupClient(httpClient);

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
