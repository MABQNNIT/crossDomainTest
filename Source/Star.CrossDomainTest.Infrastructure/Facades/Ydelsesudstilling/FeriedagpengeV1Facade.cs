#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Star.Ydelsesudstilling.ClientApi.Shared;
using Star.Ydelsesudstilling.ClientApi.V1.Feriedagpenge;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    public partial class FeriedagpengeV1Facade : ServiceFacadeBase<FeriedagpengeClient>
    {

        public async Task<GetFeriedagpengeperiodeResponseDto> GetFeriedagpengeperiode(string civilRegistrationIdentifier, int ferieafholdelsesaar)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFeriedagpengeperiodeAsync(civilRegistrationIdentifier, ferieafholdelsesaar, activeOrganisation, requestUserMetadata));
        }

        public async Task DeleteFeriedagpengeperiode(string civilRegistrationIdentifier, Guid feriedagpengeId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteFeriedagpengeperiodeAsync(civilRegistrationIdentifier, feriedagpengeId, activeOrganisation, requestUserMetadata, requestId));
        }
    }
}
