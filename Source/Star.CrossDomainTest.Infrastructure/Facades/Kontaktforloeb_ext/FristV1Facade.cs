#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Star.CrossDomainTest.Common.Helpers;
using Star.Kontaktforloeb.ClientApi.Shared;
using Star.Kontaktforloeb.ClientApi.V1.Frist;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    public partial class FristV1Facade : ServiceFacadeBase<FristClient>
    {
        public Task<GetFristResponseDto> GetFrist(string civilRegistrationIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return Execute(x => x.GetFristAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public Task UpdateFrist(string civilRegistrationIdentifier, Guid fristId, UpdateFristRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return Execute(x => x.UpdateFristAsync(fristId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }
    }
}