#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V1.CvSoegeService;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvSoegeServiceV1Facade : ServiceFacadeBase<CvSoegeServiceClient>
    {
        private readonly IJobSearchDefaultDataProvider _defaultDataProvider;
        private readonly IJobSearchEndpointProvider _endpointProvider;

        public CvSoegeServiceV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IJobSearchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IJobSearchEndpointProvider>();
        }

        public async Task<GetSearchTextResponseDto> Fritekstsoegning(Guid soegeid, int graenseForGrupper, int sidenummer, int resultatPrSide, string soegestreng, string alternativSoegestreng, Boolean? visKunJobparate, int? soegeradius, DateTime? opdateretFoer, DateTime? opdateretEfter, double? fraBreddegrad, double? fraLaengdegrad, string soegningFraPostnummer, string soegningFraBynavn, IEnumerable<JoboenskeDto> joboenskesamling_Joboenske, IEnumerable<string> joboenskeMedUddannelseSamling, IEnumerable<string> joboenskeMedErfaringSamling, IEnumerable<string> joboenskeUdenUddannelseSamling, IEnumerable<string> joboenskeUdenErfaringSamling, IEnumerable<string> kompetencesamling, IEnumerable<EducationLevelTypeCodeList> uddannelsesniveausamling, IEnumerable<string> sprogsamling, IEnumerable<DriverLicenseTypeCodeList> koerekortssamling, IEnumerable<string> postdistriktssamling, IEnumerable<string> ansaettelsesbetingelsessamling, IEnumerable<string> ansaettelsesbetingelseJobstartSamling, IEnumerable<string> ansaettelsesbetingelseArbejdstidSamling, IEnumerable<string> ansaettelsesbetingelseAnsaettelsesformSamling)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.FritekstsoegningAsync(soegeid, graenseForGrupper, sidenummer, resultatPrSide, soegestreng, alternativSoegestreng, visKunJobparate, soegeradius, opdateretFoer, opdateretEfter, fraBreddegrad, fraLaengdegrad, soegningFraPostnummer, soegningFraBynavn, joboenskesamling_Joboenske, joboenskeMedUddannelseSamling, joboenskeMedErfaringSamling, joboenskeUdenUddannelseSamling, joboenskeUdenErfaringSamling, kompetencesamling, uddannelsesniveausamling, sprogsamling, koerekortssamling, postdistriktssamling, ansaettelsesbetingelsessamling, ansaettelsesbetingelseJobstartSamling, ansaettelsesbetingelseArbejdstidSamling, ansaettelsesbetingelseAnsaettelsesformSamling, activeOrganisation, requestUserMetadata));
        }

        protected override CvSoegeServiceClient GetServiceClient(HttpClient httpClient) => new CvSoegeServiceClient(httpClient);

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
