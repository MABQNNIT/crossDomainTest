#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V2.Jobordre;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobordreV2Facade : ServiceFacadeBase<JobordreClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobordreV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<Guid> CreateJobordre(CreateJobordreRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJobordreAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateJobordre(Action<CreateJobordreRequestDtoWrapper>? action = null)
        {
            CreateJobordreRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobordreInJobordreV2Facade();
            action?.Invoke(input);
            CreateJobordreRequestDto body = input.Build();

            return await CreateJobordre(body);
        }

        public class CreateJobordreRequestDtoWrapper
        {
             public string Jobordretitel { get; set; }
             public string JobordreStilling { get; set; }
             public string ConceptUriDa { get; set; }
             public Guid? AliasIdentifier { get; set; }
             public string Jobordrebeskrivelse { get; set; }
             public string Jobordrekommentar { get; set; }
             public JobordreTypeCodeList JobordreType { get; set; }
             public JobordrestatusTypeCodeList JobordrestatusType { get; set; }
             public Boolean LangvarigJobordre { get; set; }
             public DateTime? ForventetAnsaettelsesdato { get; set; }
             public int? JobordreAntalDage { get; set; }
             public DateTime? SenesteSvardato { get; set; }
             public JobordresvarTypeCodeList? JobordresvarType { get; set; }
             public int? MaxAntalKandidater { get; set; }
             public UgentligArbejdstidTypeCodeList? UgentligArbejdstidType { get; set; }
             public ICollection<ArbejdstidsforholdTypeCodeList> Arbejdstidsforhold { get; set; }
             public int? TimerPrUge { get; set; }
             public Boolean InternJobordre { get; set; }
             public int? AntalStillinger { get; set; }
             public string UdbydendeVirksomhedsNavn { get; set; }
             public AdresseDto UdbydendeVirksomhedsAdresse { get; set; }
             public KontaktTilJobordreDto KontaktTilJobordre { get; set; }
             public MyndighedDto AnsvarligMyndighed { get; set; }
             public Boolean OprettetAfVirksomhed { get; set; }
             public int? JobannonceId { get; set; }
             public Boolean OenskerBeskedPaaEmail { get; set; }
             public AnsvarligMyndighedDto Tovholder { get; set; }
             public string InternKommentar { get; set; }
             public ICollection<MyndighedDto> PrimaereMyndigheder { get; set; }
             public Boolean TovholderOensket { get; set; }
             public Guid? JobordreIdentifier { get; set; }
             public UdbydendeVirksomhedDto UdbydendeVirksomhed { get; set; }

             public CreateJobordreRequestDto Build()
             {
                 return new CreateJobordreRequestDto(AliasIdentifier, AnsvarligMyndighed, AntalStillinger, Arbejdstidsforhold, ConceptUriDa, ForventetAnsaettelsesdato, InternJobordre, InternKommentar, JobannonceId, JobordreAntalDage, Jobordrebeskrivelse, JobordreIdentifier, Jobordrekommentar, JobordrestatusType, JobordreStilling, JobordresvarType, Jobordretitel, JobordreType, KontaktTilJobordre, LangvarigJobordre, MaxAntalKandidater, OenskerBeskedPaaEmail, OprettetAfVirksomhed, PrimaereMyndigheder, SenesteSvardato, TimerPrUge, Tovholder, TovholderOensket, UdbydendeVirksomhed, UdbydendeVirksomhedsAdresse, UdbydendeVirksomhedsNavn, UgentligArbejdstidType);
             }
        }

        public async Task<Guid> CreateJobordreFormidling(CreateJobordreFormidlingRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJobordreFormidlingAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateJobordreFormidling(Action<CreateJobordreFormidlingRequestDtoWrapper>? action = null)
        {
            CreateJobordreFormidlingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobordreFormidlingInJobordreV2Facade();
            action?.Invoke(input);
            CreateJobordreFormidlingRequestDto body = input.Build();

            return await CreateJobordreFormidling(body);
        }

        public class CreateJobordreFormidlingRequestDtoWrapper
        {
             public Guid JobordreIdentifier { get; set; }
             public Guid? FormidlingsIdentifier { get; set; }
             public string Beskrivelse { get; set; }
             public AnsvarligMyndighedDto AnsvarligMyndighed { get; set; }
             public ICollection<FormidlingKandidatDto> Kandidater { get; set; }

             public CreateJobordreFormidlingRequestDto Build()
             {
                 return new CreateJobordreFormidlingRequestDto(AnsvarligMyndighed, Beskrivelse, FormidlingsIdentifier, JobordreIdentifier, Kandidater);
             }
        }

        public async Task<GetCompanyJobcenterAffiliationResponseDto> GetCompanyJobcenterAffiliation(string cvr, string pNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyJobcenterAffiliationAsync(cvr, pNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobordreResponseDto> GetJobordre(Guid jobordreIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobordreAsync(jobordreIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobordreForVirksomhedResponseDto> GetJobordreForVirksomhed(string cvrEnhedsid, string pNummer, JobordreTypeCodeList jobordreType, IEnumerable<JobordrestatusTypeCodeList> jobordrestatusTyper)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobordreForVirksomhedAsync(cvrEnhedsid, pNummer, jobordreType, jobordrestatusTyper, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobordrePaaTypeOgStatusResponseDto> GetJobordrePaaTypeOgStatus(JobordreTypeCodeList jobordreType, IEnumerable<JobordrestatusTypeCodeList> jobordrestatusTyper, DateTime? opdateretEfter)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobordrePaaTypeOgStatusAsync(jobordreType, jobordrestatusTyper, opdateretEfter, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateJobordre(Guid jobordreIdentifier, UpdateJobordreRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobordreAsync(jobordreIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobordre(Guid jobordreIdentifier, Action<UpdateJobordreRequestDtoWrapper>? action = null)
        {
            UpdateJobordreRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobordreInJobordreV2Facade();
            action?.Invoke(input);
            UpdateJobordreRequestDto body = input.Build();

            await UpdateJobordre(jobordreIdentifier, body);
        }

        public class UpdateJobordreRequestDtoWrapper
        {
             public string Jobordretitel { get; set; }
             public string JobordreStilling { get; set; }
             public string ConceptUriDa { get; set; }
             public Guid? AliasIdentifier { get; set; }
             public string Jobordrebeskrivelse { get; set; }
             public string Jobordrekommentar { get; set; }
             public JobordreTypeCodeList JobordreType { get; set; }
             public JobordrestatusTypeCodeList JobordrestatusType { get; set; }
             public Boolean LangvarigJobordre { get; set; }
             public DateTime? ForventetAnsaettelsesdato { get; set; }
             public int? JobordreAntalDage { get; set; }
             public DateTime? SenesteSvardato { get; set; }
             public JobordresvarTypeCodeList? JobordresvarType { get; set; }
             public int? MaxAntalKandidater { get; set; }
             public UgentligArbejdstidTypeCodeList? UgentligArbejdstidType { get; set; }
             public ICollection<ArbejdstidsforholdTypeCodeList> Arbejdstidsforhold { get; set; }
             public int? TimerPrUge { get; set; }
             public Boolean InternJobordre { get; set; }
             public int? AntalStillinger { get; set; }
             public string UdbydendeVirksomhedsNavn { get; set; }
             public AdresseDto UdbydendeVirksomhedsAdresse { get; set; }
             public KontaktTilJobordreDto KontaktTilJobordre { get; set; }
             public MyndighedDto AnsvarligMyndighed { get; set; }
             public Boolean OprettetAfVirksomhed { get; set; }
             public int? JobannonceId { get; set; }
             public Boolean OenskerBeskedPaaEmail { get; set; }
             public AnsvarligMyndighedDto Tovholder { get; set; }
             public string InternKommentar { get; set; }
             public ICollection<MyndighedDto> PrimaereMyndigheder { get; set; }
             public Boolean TovholderOensket { get; set; }
             public string OpdateringskommentarJobordre { get; set; }

             public UpdateJobordreRequestDto Build()
             {
                 return new UpdateJobordreRequestDto(AliasIdentifier, AnsvarligMyndighed, AntalStillinger, Arbejdstidsforhold, ConceptUriDa, ForventetAnsaettelsesdato, InternJobordre, InternKommentar, JobannonceId, JobordreAntalDage, Jobordrebeskrivelse, Jobordrekommentar, JobordrestatusType, JobordreStilling, JobordresvarType, Jobordretitel, JobordreType, KontaktTilJobordre, LangvarigJobordre, MaxAntalKandidater, OenskerBeskedPaaEmail, OpdateringskommentarJobordre, OprettetAfVirksomhed, PrimaereMyndigheder, SenesteSvardato, TimerPrUge, Tovholder, TovholderOensket, UdbydendeVirksomhedsAdresse, UdbydendeVirksomhedsNavn, UgentligArbejdstidType);
             }
        }

        public async Task UpdateJobordreAnsvar(Guid jobordreIdentifier, UpdateJobordreAnsvarRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobordreAnsvarAsync(jobordreIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobordreAnsvar(Guid jobordreIdentifier, Action<UpdateJobordreAnsvarRequestDtoWrapper>? action = null)
        {
            UpdateJobordreAnsvarRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobordreAnsvarInJobordreV2Facade();
            action?.Invoke(input);
            UpdateJobordreAnsvarRequestDto body = input.Build();

            await UpdateJobordreAnsvar(jobordreIdentifier, body);
        }

        public class UpdateJobordreAnsvarRequestDtoWrapper
        {
             public MyndighedDto AnsvarligMyndighed { get; set; }
             public OvergivelsesAarsagTypeCodeList OvergivelsesAarsag { get; set; }

             public UpdateJobordreAnsvarRequestDto Build()
             {
                 return new UpdateJobordreAnsvarRequestDto(AnsvarligMyndighed, OvergivelsesAarsag);
             }
        }

        public async Task UpdateJobordreFormidling(UpdateJobordreFormidlingRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobordreFormidlingAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobordreFormidling(Action<UpdateJobordreFormidlingRequestDtoWrapper>? action = null)
        {
            UpdateJobordreFormidlingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobordreFormidlingInJobordreV2Facade();
            action?.Invoke(input);
            UpdateJobordreFormidlingRequestDto body = input.Build();

            await UpdateJobordreFormidling(body);
        }

        public class UpdateJobordreFormidlingRequestDtoWrapper
        {
             public Guid JobordreIdentifier { get; set; }
             public string Personnummer { get; set; }
             public FormidlingsstatusTypeCodeList FormidlingsstatusType { get; set; }
             public string KommentarOmKandidat { get; set; }
             public string KandidatUrl { get; set; }
             public string OpdateringskommentarFormidling { get; set; }

             public UpdateJobordreFormidlingRequestDto Build()
             {
                 return new UpdateJobordreFormidlingRequestDto(FormidlingsstatusType, JobordreIdentifier, KandidatUrl, KommentarOmKandidat, OpdateringskommentarFormidling, Personnummer);
             }
        }

        public async Task UpdateJobordreStatus(Guid jobordreIdentifier, UpdateJobordreStatusRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobordreStatusAsync(jobordreIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobordreStatus(Guid jobordreIdentifier, Action<UpdateJobordreStatusRequestDtoWrapper>? action = null)
        {
            UpdateJobordreStatusRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobordreStatusInJobordreV2Facade();
            action?.Invoke(input);
            UpdateJobordreStatusRequestDto body = input.Build();

            await UpdateJobordreStatus(jobordreIdentifier, body);
        }

        public class UpdateJobordreStatusRequestDtoWrapper
        {
             public JobordrestatusTypeCodeList JobordrestatusType { get; set; }
             public string OpdateringskommentarJobordre { get; set; }

             public UpdateJobordreStatusRequestDto Build()
             {
                 return new UpdateJobordreStatusRequestDto(JobordrestatusType, OpdateringskommentarJobordre);
             }
        }

        protected override JobordreClient GetServiceClient(HttpClient httpClient) => new JobordreClient(httpClient);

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
