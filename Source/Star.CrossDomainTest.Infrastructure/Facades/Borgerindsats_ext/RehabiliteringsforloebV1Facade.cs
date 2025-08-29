#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Rehabiliteringsforloeb;
using Star.CrossDomainTest.Common.Helpers;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    public partial class RehabiliteringsforloebV1Facade : ServiceFacadeBase<RehabiliteringsforloebClient>
    {
        public Task<GetRehabiliteringsforloebResponseDto> GetRehabiliteringsforloeb(string civilRegistrationIdentifier, Guid rehabiliteringsforloebId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return Execute(x => x.GetRehabiliteringsforloebAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata));
        }

        public Task UpdateRehabiliteringsforloeb(string civilRegistrationIdentifier, Guid rehabiliteringsforloebId, UpdateRehabiliteringsforloebRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return Execute(x => x.UpdateRehabiliteringsforloebAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata, requestId, body));
        }
    }
}
