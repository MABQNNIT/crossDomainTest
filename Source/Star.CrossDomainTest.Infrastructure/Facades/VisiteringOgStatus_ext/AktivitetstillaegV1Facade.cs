#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Star.CrossDomainTest.Common.Helpers;
using Star.VisiteringOgStatus.ClientApi.Shared;
using Star.VisiteringOgStatus.ClientApi.V1.Aktivitetstillaeg;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    public partial class AktivitetstillaegV1Facade : ServiceFacadeBase<AktivitetstillaegClient>
    {
        public Task<GetAktivitetstillaegResponseDto> GetAktivitetstillaeg(string civilRegistrationIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return Execute(x => x.GetAktivitetstillaegAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public Task UpdateAktivitetstillaeg(string civilRegistrationIdentifier, Guid aktivitetstillaegId, UpdateAktivitetstillaegRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return Execute(x => x.UpdateAktivitetstillaegAsync(civilRegistrationIdentifier, aktivitetstillaegId, activeOrganisation, requestUserMetadata, requestId, body));
        }
    }
}