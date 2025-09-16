#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.CodeLists;
using Star.Kontaktforloeb.ClientApi.V1.AfholdtSamtale;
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
    public partial class AfholdtSamtaleV1Facade : ServiceFacadeBase<AfholdtSamtaleClient>
    {
        private readonly IKontaktforloebDefaultDataProvider _defaultDataProvider;
        private readonly IKontaktforloebEndpointProvider _endpointProvider;

        public AfholdtSamtaleV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKontaktforloebDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKontaktforloebEndpointProvider>();
        }

        public async Task<Guid> CreateAfholdtSamtale(CreateAfholdtSamtaleRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAfholdtSamtaleAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAfholdtSamtale(Action<CreateAfholdtSamtaleRequestDtoWrapper>? action = null)
        {
            CreateAfholdtSamtaleRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAfholdtSamtaleInAfholdtSamtaleV1Facade();
            action?.Invoke(input);
            CreateAfholdtSamtaleRequestDto body = input.Build();

            return await CreateAfholdtSamtale(body);
        }

        public class CreateAfholdtSamtaleRequestDtoWrapper
        {
             public SamtaleTypeCodeList SamtaleType { get; set; }
             public Guid? IndkaldelseId { get; set; }
             public AnsvarligMyndighedDto AfholdendeMyndighed { get; set; }
             public DateTime MoedeStarttidspunkt { get; set; }
             public SamtaleformTypeCodeList Samtaleform { get; set; }
             public Boolean GaestendeMyndighedIndkaldt { get; set; }
             public MoededeltagelseStatusTypeCodeList? MoededeltagelseStatus { get; set; }
             public string Aftalebeskrivelse { get; set; }
             public Guid? AfholdtSamtaleIdentifier { get; set; }
             public ICollection<MoededeltagerDto> Moededeltagere { get; set; }

             public CreateAfholdtSamtaleRequestDto Build()
             {
                 return new CreateAfholdtSamtaleRequestDto(AfholdendeMyndighed, AfholdtSamtaleIdentifier, Aftalebeskrivelse, GaestendeMyndighedIndkaldt, IndkaldelseId, MoededeltagelseStatus, Moededeltagere, MoedeStarttidspunkt, Samtaleform, SamtaleType);
             }
        }

        public async Task<Guid> CreateMoededeltager(Guid afholdtSamtaleIdentifier, CreateMoededeltagerRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateMoededeltagerAsync(civilRegistrationIdentifier, afholdtSamtaleIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateMoededeltager(Guid afholdtSamtaleIdentifier, Action<CreateMoededeltagerRequestDtoWrapper>? action = null)
        {
            CreateMoededeltagerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateMoededeltagerInAfholdtSamtaleV1Facade();
            action?.Invoke(input);
            CreateMoededeltagerRequestDto body = input.Build();

            return await CreateMoededeltager(afholdtSamtaleIdentifier, body);
        }

        public class CreateMoededeltagerRequestDtoWrapper
        {
             public string Navn { get; set; }
             public string EksterntId { get; set; }
             public Guid? DeltagerIdentifier { get; set; }
             public SamtaleformTypeCodeList Deltagelsesform { get; set; }
             public DeltagerrolleTypeCodeList Deltagerrolle { get; set; }

             public CreateMoededeltagerRequestDto Build()
             {
                 return new CreateMoededeltagerRequestDto(Deltagelsesform, DeltagerIdentifier, Deltagerrolle, EksterntId, Navn);
             }
        }

        public async Task DeleteMoededeltager(Guid afholdtSamtaleIdentifier, Guid moededeltagerIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteMoededeltagerAsync(civilRegistrationIdentifier, afholdtSamtaleIdentifier, moededeltagerIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetAfholdtSamtaleResponseDto> GetAfholdteSamtaler()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAfholdteSamtalerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAfholdtSamtaleResponseDto> GetAfholdtSamtale(Guid afholdtSamtaleIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAfholdtSamtaleAsync(afholdtSamtaleIdentifier, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateAfholdtSamtale(Guid afholdtSamtaleIdentifier, UpdateAfholdtSamtaleRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAfholdtSamtaleAsync(civilRegistrationIdentifier, afholdtSamtaleIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAfholdtSamtale(Guid afholdtSamtaleIdentifier, Action<UpdateAfholdtSamtaleRequestDtoWrapper>? action = null)
        {
            UpdateAfholdtSamtaleRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAfholdtSamtaleInAfholdtSamtaleV1Facade();
            action?.Invoke(input);
            UpdateAfholdtSamtaleRequestDto body = input.Build();

            await UpdateAfholdtSamtale(afholdtSamtaleIdentifier, body);
        }

        public class UpdateAfholdtSamtaleRequestDtoWrapper
        {
             public SamtaleTypeCodeList SamtaleType { get; set; }
             public Guid? IndkaldelseId { get; set; }
             public AnsvarligMyndighedDto AfholdendeMyndighed { get; set; }
             public DateTime MoedeStarttidspunkt { get; set; }
             public SamtaleformTypeCodeList Samtaleform { get; set; }
             public Boolean GaestendeMyndighedIndkaldt { get; set; }
             public MoededeltagelseStatusTypeCodeList? MoededeltagelseStatus { get; set; }
             public string Aftalebeskrivelse { get; set; }
             public string Berigtigelseskommentar { get; set; }

             public UpdateAfholdtSamtaleRequestDto Build()
             {
                 return new UpdateAfholdtSamtaleRequestDto(AfholdendeMyndighed, Aftalebeskrivelse, Berigtigelseskommentar, GaestendeMyndighedIndkaldt, IndkaldelseId, MoededeltagelseStatus, MoedeStarttidspunkt, Samtaleform, SamtaleType);
             }
        }

        public async Task UpdateMoededeltager(Guid afholdtSamtaleIdentifier, Guid moededeltagerIdentifier, UpdateMoededeltagerRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateMoededeltagerAsync(civilRegistrationIdentifier, afholdtSamtaleIdentifier, moededeltagerIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateMoededeltager(Guid afholdtSamtaleIdentifier, Guid moededeltagerIdentifier, Action<UpdateMoededeltagerRequestDtoWrapper>? action = null)
        {
            UpdateMoededeltagerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateMoededeltagerInAfholdtSamtaleV1Facade();
            action?.Invoke(input);
            UpdateMoededeltagerRequestDto body = input.Build();

            await UpdateMoededeltager(afholdtSamtaleIdentifier, moededeltagerIdentifier, body);
        }

        public class UpdateMoededeltagerRequestDtoWrapper
        {
             public string Navn { get; set; }
             public string EksterntId { get; set; }

             public UpdateMoededeltagerRequestDto Build()
             {
                 return new UpdateMoededeltagerRequestDto(EksterntId, Navn);
             }
        }

        protected override AfholdtSamtaleClient GetServiceClient(HttpClient httpClient) => new AfholdtSamtaleClient(httpClient);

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
