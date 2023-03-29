using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy.V2
{
    public class EscoStarV2Facade : ServiceFacadeBase<EscoStarClient>
    {
        public EscoStarV2Facade(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
        }

        public async Task<OccupationDto> GetOccupation(string conceptUri)
        {
            ActiveOrganisationDto activeOrganisation = TaxonomyHeaderFactory.CreateActiveOrganisation();
            RequestUserMetadataDto requestUserMetadata = TaxonomyHeaderFactory.CreateRequestUserMetadata(SecurityContext);

            GetOccupationResponseDto result = await Execute(x => x.GetOccupationAsync(conceptUri, activeOrganisation, requestUserMetadata));
            return result.Occupation;
        }

        public async Task<ICollection<OccupationDto>> GetOccupations()
        {
            ActiveOrganisationDto activeOrganisation = TaxonomyHeaderFactory.CreateActiveOrganisation();
            RequestUserMetadataDto requestUserMetadata = TaxonomyHeaderFactory.CreateRequestUserMetadata(SecurityContext);

            var result = await Execute(x => x.GetOccupationsAsync(activeOrganisation, requestUserMetadata));
            return result.Occupations;
        }

        public async Task UpdateOccupation(UpdateOccupationDto occupation)
        {
            ActiveOrganisationDto activeOrganisation = TaxonomyHeaderFactory.CreateActiveOrganisation();
            RequestUserMetadataDto requestUserMetadata = TaxonomyHeaderFactory.CreateRequestUserMetadata(SecurityContext);

            //string? additionalInformation = null;
            //string conceptUriDa = "http://data.europa.eu/esco/occupation/b73c752b-9858-4f53-82de-f3a340cbcae9";
            //string descriptionDa = "Epidemiologer centrerer deres forskning på oprindelsen og årsagerne til sygdomsudbrud hos mennesker. De fastlægger, hvordan sygdomme spredes, og fremsætter forslag til risikoforebyggende foranstaltninger for sundhedsorganer.";
            //EscoStarStatusCodeList escoStarStatus = EscoStarStatusCodeList.Aktiv;
            //EscoStarTypeCodeList escoStarType = EscoStarTypeCodeList.IkkeDefineret;
            //string preferredLabelDa = "epidemiolog";
            //EuEscoStatusTypeCodeList euescoStatusType = EuEscoStatusTypeCodeList.Opdateret;
            //UpdateOccupationRequestDto? request = new UpdateOccupationRequestDto(new UpdateOccupationDto(additionalInformation, conceptUriDa, descriptionDa, escoStarStatus, escoStarType, euescoStatusType, preferredLabelDa));
            UpdateOccupationRequestDto? request = new UpdateOccupationRequestDto(occupation);

            await Execute(x => x.UpdateOccupationAsync(activeOrganisation, requestUserMetadata, Guid.NewGuid().ToString(), request, new CancellationToken()));
        }

        //protected override string GetEndpoint() => "https://localhost:44309/";
        protected override string GetEndpoint() => "https://localhost:5001/";

        protected override EscoStarClient GetServiceClient(HttpClient httpClient) => new EscoStarClient(httpClient);
    }
}