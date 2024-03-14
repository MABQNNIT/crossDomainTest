#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Besked;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    public partial class BeskedV1Facade : ServiceFacadeBase<BeskedClient>
    {
        public Task<GetBeskederResponseDto> GetBeskeder(string civilRegistrationIdentifier, DateTime? startTidspunkt, DateTime? slutTidspunkt, EntityTypeCodeList? entitetstype, int? antalBeskeder, int? sidenummer = null, int? sideStoerrelse = null)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return Execute(x => x.GetBeskederAsync(civilRegistrationIdentifier, startTidspunkt, slutTidspunkt, entitetstype, antalBeskeder, sidenummer, sideStoerrelse, activeOrganisation, requestUserMetadata));
        }
    }
}