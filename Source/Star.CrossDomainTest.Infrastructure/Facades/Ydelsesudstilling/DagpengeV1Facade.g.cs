#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.ClientApi.V1.Dagpenge;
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
    public partial class DagpengeV1Facade : ServiceFacadeBase<DagpengeClient>
    {
        private readonly IYdelsesudstillingDefaultDataProvider _defaultDataProvider;
        private readonly IYdelsesudstillingEndpointProvider _endpointProvider;

        public DagpengeV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IYdelsesudstillingDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IYdelsesudstillingEndpointProvider>();
        }

        public async Task<Guid> CreateDagpenge(CreateDagpengeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateDagpengeAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateDagpenge(Action<CreateDagpengeRequestDtoWrapper>? action = null)
        {
            CreateDagpengeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateDagpengeInDagpengeV1Facade();
            action?.Invoke(input);
            CreateDagpengeRequestDto body = input.Build();

            return await CreateDagpenge(body);
        }

        public class CreateDagpengeRequestDtoWrapper
        {
             public Guid? DagpengeId { get; set; }
             public string Udbetalingsmaaned { get; set; }
             public InsuranceCategoryTypeCodeList? Forsikringsgrad { get; set; }
             public double? UltimoMaanedssats { get; set; }
             public double? TimerFrivilligtUloennetArbejde { get; set; }
             public double FradragForUdbetaltElevloen { get; set; }
             public ICollection<DagMedBelaegningDto> DageMedBelaegning { get; set; }
             public double PrimoMaanedssats { get; set; }
             public double UdbetalteTimerPrimoSats { get; set; }
             public double? UdbetalteTimerUltimoSats { get; set; }
             public double ForbrugteDagpengetimer { get; set; }
             public double Karantaenetimer { get; set; }

             public CreateDagpengeRequestDto Build()
             {
                 return new CreateDagpengeRequestDto(DageMedBelaegning, DagpengeId, ForbrugteDagpengetimer, Forsikringsgrad, FradragForUdbetaltElevloen, Karantaenetimer, PrimoMaanedssats, TimerFrivilligtUloennetArbejde, Udbetalingsmaaned, UdbetalteTimerPrimoSats, UdbetalteTimerUltimoSats, UltimoMaanedssats);
             }
        }

        public async Task<Guid> CreateUgerMedSupplerendeDagpenge(CreateUgerMedSupplerendeDagpengeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateUgerMedSupplerendeDagpengeAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateUgerMedSupplerendeDagpenge(Action<CreateUgerMedSupplerendeDagpengeRequestDtoWrapper>? action = null)
        {
            CreateUgerMedSupplerendeDagpengeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateUgerMedSupplerendeDagpengeInDagpengeV1Facade();
            action?.Invoke(input);
            CreateUgerMedSupplerendeDagpengeRequestDto body = input.Build();

            return await CreateUgerMedSupplerendeDagpenge(body);
        }

        public class CreateUgerMedSupplerendeDagpengeRequestDtoWrapper
        {
             public string StartRapporteringsuge { get; set; }
             public string SlutRapporteringsuge { get; set; }
             public ICollection<UgerMedSupplerendeDagpengeDto> UgerMedSupplerendeDagpenge { get; set; }

             public CreateUgerMedSupplerendeDagpengeRequestDto Build()
             {
                 return new CreateUgerMedSupplerendeDagpengeRequestDto(SlutRapporteringsuge, StartRapporteringsuge, UgerMedSupplerendeDagpenge);
             }
        }

        public async Task DeleteDagpenge(Guid dagpengeId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteDagpengeAsync(dagpengeId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetDagpengeResponseDto> GetDagpenge(string startDagpengemaaned, string slutDagpengemaaned)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetDagpengeAsync(civilRegistrationIdentifier, startDagpengemaaned, slutDagpengemaaned, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetFleurDataResponseDto> GetFleurData()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFleurDataAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetUgerMedSupplerendeDagpengeResponseDto> GetUgerMedSupplerendeDagpenge(string startDagpengeuge, string slutDagpengeuge)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetUgerMedSupplerendeDagpengeAsync(civilRegistrationIdentifier, startDagpengeuge, slutDagpengeuge, activeOrganisation, requestUserMetadata));
        }

        protected override DagpengeClient GetServiceClient(HttpClient httpClient) => new DagpengeClient(httpClient);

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
