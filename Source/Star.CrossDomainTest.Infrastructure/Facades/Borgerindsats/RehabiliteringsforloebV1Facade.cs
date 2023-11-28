#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Rehabiliteringsforloeb;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    public partial class RehabiliteringsforloebV1Facade : ServiceFacadeBase<RehabiliteringsforloebClient>
    {
        public async Task<GetRehabiliteringsforloebResponseDto> GetRehabiliteringsforloeb(string civilRegistrationIdentifier, Guid? rehabiliteringsforloebId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetRehabiliteringsforloebAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateRehabiliteringsforloeb(string civilRegistrationIdentifier, Guid rehabiliteringsforloebId, UpdateRehabiliteringsforloebRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateRehabiliteringsforloebAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata, requestId, body));
        }
    }
}
