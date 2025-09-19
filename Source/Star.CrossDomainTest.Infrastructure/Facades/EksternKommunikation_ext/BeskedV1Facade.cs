#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Star.CrossDomainTest.Common.Helpers;
using Star.EksternKommunikation.ClientApi.V1.Besked;
using Star.EksternKommunikation.CodeLists;
using Star.Foundation.ClientApi;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    public partial class BeskedV1Facade : ServiceFacadeBase<BeskedClient>
    {
        public Task<GetBeskederResponseDto> GetBeskeder(string civilRegistrationIdentifier, DateTime? startTidspunkt, DateTime? slutTidspunkt, EntityTypeCodeList? entitetstype, int? antalBeskeder)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return Execute(x => x.GetBeskederAsync(civilRegistrationIdentifier, startTidspunkt, slutTidspunkt, entitetstype, antalBeskeder, null, activeOrganisation, requestUserMetadata));
        }
    }
}