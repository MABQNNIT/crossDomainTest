#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    public partial class EscoStarV2Facade : ServiceFacadeBase<EscoStarClient>
    {
        public async Task<GetOccupationsResponseDto> GetOccupations(string idempotentHeader)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetOccupationsAsync(activeOrganisation, requestUserMetadata), idempotentHeader);
        }
    }
}

#pragma warning restore CS8618 //Non-nullable property
