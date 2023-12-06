#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Star.Kontaktforloeb.ClientApi.Shared;
using Star.Kontaktforloeb.ClientApi.V1.Frist;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    public partial class FristV1Facade : ServiceFacadeBase<FristClient>
    {
        public async Task<GetFristResponseDto> GetFrist(string civilRegistrationIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFristAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateFrist(string civilRegistrationIdentifier, Guid fristId, UpdateFristRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateFristAsync(fristId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }
    }
}