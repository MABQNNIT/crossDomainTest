#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.ClientApi.V1.CvSoege;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvSoegeV1Facade : ServiceFacadeBase<CvSoegeClient>
    {
        private readonly IJobSearchDefaultDataProvider _defaultDataProvider;
        private readonly IJobSearchEndpointProvider _endpointProvider;

        public CvSoegeV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IJobSearchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IJobSearchEndpointProvider>();
        }

        public async Task<GetSearchTextResponseDto> Fritekstsoegning(SearchTextInputDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.FritekstsoegningAsync(activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetSearchTextResponseDto> Fritekstsoegning(Action<SearchTextInputDtoWrapper>? action = null)
        {
            SearchTextInputDtoWrapper input = _defaultDataProvider.GetDefaultDataForFritekstsoegningInCvSoegeV1Facade();
            action?.Invoke(input);
            SearchTextInputDto body = input.Build();

            return await Fritekstsoegning(body);
        }

        public class SearchTextInputDtoWrapper
        {
             public Guid Soegeid { get; set; }
             public int GraenseForGrupper { get; set; }
             public int Sidenummer { get; set; }
             public int ResultatPrSide { get; set; }
             public string Soegestreng { get; set; }
             public string AlternativSoegestreng { get; set; }
             public Boolean? VisKunJobparate { get; set; }
             public int? Soegeradius { get; set; }
             public DateTime? OpdateretFoer { get; set; }
             public DateTime? OpdateretEfter { get; set; }
             public double? FraBreddegrad { get; set; }
             public double? FraLaengdegrad { get; set; }
             public string SoegningFraPostnummer { get; set; }
             public string SoegningFraBynavn { get; set; }
             public JoboenskeSamlingDto JoboenskeSamling { get; set; }
             public JoboenskeMedUddannelseSamlingDto JoboenskeMedUddannelseSamling { get; set; }
             public JoboenskeMedErfaringSamlingDto JoboenskeMedErfaringSamling { get; set; }
             public JoboenskeMedErfaringIndenfor2AarSamlingDto JoboenskeMedErfaringIndenfor2AarSamling { get; set; }
             public JoboenskeMedErfaringIndenfor5AarSamlingDto JoboenskeMedErfaringIndenfor5AarSamling { get; set; }
             public JoboenskeUdenUddannelseSamlingDto JoboenskeUdenUddannelseSamling { get; set; }
             public JoboenskeUdenErfaringSamlingDto JoboenskeUdenErfaringSamling { get; set; }
             public KompetenceSamlingDto KompetenceSamling { get; set; }
             public UddannelsesniveauSamlingDto UddannelsesniveauSamling { get; set; }
             public SprogSamlingDto SprogSamling { get; set; }
             public KoerekortsSamlingDto KoerekortsSamling { get; set; }
             public PostdistriktsSamlingDto PostdistriktsSamling { get; set; }
             public AnsaettelsesbetingelsesSamlingDto AnsaettelsesbetingelsesSamling { get; set; }
             public AnsaettelsesbetingelseJobstartSamlingDto AnsaettelsesbetingelseJobstartSamling { get; set; }
             public AnsaettelsesbetingelseArbejdstidSamlingDto AnsaettelsesbetingelseArbejdstidSamling { get; set; }
             public AnsaettelsesbetingelseAnsaettelsesformSamlingDto AnsaettelsesbetingelseAnsaettelsesformSamling { get; set; }
             public KontaktgruppeSamlingDto KontaktgruppeSamling { get; set; }
             public PersonkategoriSamlingDto PersonkategoriSamling { get; set; }
             public BorgerfritagelsesSamlingDto BorgerfritagelsesSamling { get; set; }
             public JobcenterSamlingDto JobcenterSamling { get; set; }
             public AkasseSamlingDto AkasseSamling { get; set; }
             public CvSoegbarhedsstatusSamlingDto CvSoegbarhedsstatusSamling { get; set; }
             public CvStatusSamlingDto CvStatusSamling { get; set; }
             public CvKravSamlingDto CvKravSamling { get; set; }

             public SearchTextInputDto Build()
             {
                 return new SearchTextInputDto(AkasseSamling, AlternativSoegestreng, AnsaettelsesbetingelseAnsaettelsesformSamling, AnsaettelsesbetingelseArbejdstidSamling, AnsaettelsesbetingelseJobstartSamling, AnsaettelsesbetingelsesSamling, BorgerfritagelsesSamling, CvKravSamling, CvSoegbarhedsstatusSamling, CvStatusSamling, FraBreddegrad, FraLaengdegrad, GraenseForGrupper, JobcenterSamling, JoboenskeMedErfaringIndenfor2AarSamling, JoboenskeMedErfaringIndenfor5AarSamling, JoboenskeMedErfaringSamling, JoboenskeMedUddannelseSamling, JoboenskeSamling, JoboenskeUdenErfaringSamling, JoboenskeUdenUddannelseSamling, KoerekortsSamling, KompetenceSamling, KontaktgruppeSamling, OpdateretEfter, OpdateretFoer, PersonkategoriSamling, PostdistriktsSamling, ResultatPrSide, Sidenummer, Soegeid, Soegeradius, Soegestreng, SoegningFraBynavn, SoegningFraPostnummer, SprogSamling, UddannelsesniveauSamling, VisKunJobparate);
             }
        }

        public async Task<GetSearchTextResponseDto> PerformFritekstsoegning(SearchTextInputDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.PerformFritekstsoegningAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetSearchTextResponseDto> PerformFritekstsoegning(Action<SearchTextInputDtoWrapper>? action = null)
        {
            SearchTextInputDtoWrapper input = _defaultDataProvider.GetDefaultDataForPerformFritekstsoegningInCvSoegeV1Facade();
            action?.Invoke(input);
            SearchTextInputDto body = input.Build();

            return await PerformFritekstsoegning(body);
        }

        protected override CvSoegeClient GetServiceClient(HttpClient httpClient) => new CvSoegeClient(httpClient);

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
