using Star.CrossDomainTest.Common.Helpers;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V3.Cv;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public partial class CvV3Facade : ServiceFacadeBase<CvClient>
    {
        public Task<GetCvResponseDto> GetCv(string civilRegistrationIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(base.SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(base.SecurityContext);

            return Execute(x => x.GetCvAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public Task<Guid> CreateCvReference(string civilRegistrationIdentifier, CreateCvReferenceRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return Execute(x => x.CreateCvReferenceAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }
    }
}