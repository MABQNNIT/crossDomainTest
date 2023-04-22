using System;
using System.Net.Http;
using System.Threading.Tasks;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V1.CvSoege;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch.V1;

public class CvSoegeV1Facade : ServiceFacadeBase<CvSoegeClient>
{
    public CvSoegeV1Facade(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
    {
    }

    public async Task FritekstsoegningAsync()
    {
        ActiveOrganisationDto activeOrganisation = JobSearchHeaderFactory.CreateActiveOrganisation();
        RequestUserMetadataDto requestUserMetadata = JobSearchHeaderFactory.CreateRequestUserMetadata(SecurityContext);
        var body = new SearchTextInputDto(
            akasseSamling: null,
            alternativSoegestreng: null,
            ansaettelsesbetingelseAnsaettelsesformSamling: null,
            ansaettelsesbetingelseArbejdstidSamling: null,
            ansaettelsesbetingelseJobstartSamling: null,
            ansaettelsesbetingelsesSamling: null,
            borgerfritagelsesSamling: null,
            cvKravSamling: null,
            cvSoegbarhedsstatusSamling: null,
            cvStatusSamling: null,
            fraBreddegrad: null,
            fraLaengdegrad: null,
            graenseForGrupper: 1,
            jobcenterSamling: null,
            joboenskeMedErfaringIndenfor2AarSamling: null,
            joboenskeMedErfaringIndenfor5AarSamling: null,
            joboenskeMedErfaringSamling: null,
            joboenskeMedUddannelseSamling: null,
            joboenskeSamling: null,
            joboenskeUdenErfaringSamling: null,
            joboenskeUdenUddannelseSamling: null,
            koerekortsSamling: null,
            kompetenceSamling: null,
            kontaktgruppeSamling: null,
            opdateretEfter: null,
            opdateretFoer: null,
            personkategoriSamling: null,
            postdistriktsSamling: null,
            resultatPrSide: 3,
            sidenummer: 1,
            soegeid: Guid.NewGuid(),
            soegeradius: null,
            soegestreng: null,
            soegningFraBynavn: null,
            soegningFraPostnummer: null,
            sprogSamling: null,
            uddannelsesniveauSamling: null,
            visKunJobparate: null);

        await Execute(x => x.FritekstsoegningAsync(activeOrganisation, requestUserMetadata, body));
    }

    protected override CvSoegeClient GetServiceClient(HttpClient httpClient) => new CvSoegeClient(httpClient);

    protected override string GetEndpoint() => "https://localhost:5010/";
}