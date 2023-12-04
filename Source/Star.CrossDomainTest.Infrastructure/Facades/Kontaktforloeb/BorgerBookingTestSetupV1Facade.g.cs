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
             public Boolean PersonligtFremmoede { get; set; }
             public Boolean TelefoniskMoede { get; set; }
             public DateTime FoersteMoedetid { get; set; }
             public DateTime SidsteMoedetid { get; set; }
             public string Moedetitel { get; set; }
             public int? Fejlkode { get; set; }
             public string FejlendeMetode { get; set; }
             public Boolean DigitaltMoede { get; set; }
             public int AntalSlots { get; set; }
             public int AntalPladserPrSlot { get; set; }

             public CreateTestMoedeRequestDto Build()
             {
                 return new CreateTestMoedeRequestDto(AntalPladserPrSlot, AntalSlots, DigitaltMoede, FejlendeMetode, Fejlkode, FoersteMoedetid, Jobcenterkode, Moedetitel, PersonligtFremmoede, SamtaleType, SidsteMoedetid, TelefoniskMoede);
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

        protected override BorgerBookingTestSetupClient GetServiceClient(HttpClient httpClient) => new BorgerBookingTestSetupClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.ImpersonatedAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.ImpersonatedAuthority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.CallingAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.CallingAuthority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Caller.CallerType, securityContext.Caller.Email, securityContext.Caller.Identifier, securityContext.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
