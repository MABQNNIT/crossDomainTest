#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V1.SocialAid;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class SocialAidV1Facade : ServiceFacadeBase<SocialAidClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public SocialAidV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<GetSocialAidResponseDto> GetSocialAid(Guid socialAidIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSocialAidAsync(civilRegistrationIdentifier, socialAidIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSocialAidHistoryResponseDto> GetSocialAidHistory()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSocialAidHistoryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSocialAidsResponseDto> GetSocialAids()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSocialAidsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task SaveSocialAid(SaveSocialAidRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SaveSocialAidAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SaveSocialAid(Action<SaveSocialAidRequestDtoWrapper>? action = null)
        {
            SaveSocialAidRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSaveSocialAidInSocialAidV1Facade();
            action?.Invoke(input);
            SaveSocialAidRequestDto body = input.Build();

            await SaveSocialAid(body);
        }

        public class SaveSocialAidRequestDtoWrapper
        {
             public Guid SocialAidIdentifier { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public ContactGroupTypeCodeList? ContactGroup { get; set; }
             public string RateLevelKey { get; set; }
             public string LawSource { get; set; }
             public BenefitAgreementTypeCodeList? BenefitAgreementType { get; set; }

             public SaveSocialAidRequestDto Build()
             {
                 return new SaveSocialAidRequestDto(ContactGroup, RateLevelKey, SocialAidIdentifier, LawSource, EndDate, StartDate, BenefitAgreementType);
             }
        }

        protected override SocialAidClient GetServiceClient(HttpClient httpClient) => new SocialAidClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto(securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
