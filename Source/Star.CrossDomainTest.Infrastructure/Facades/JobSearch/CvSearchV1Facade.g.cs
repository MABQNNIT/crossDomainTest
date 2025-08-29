#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V1.CvSearch;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvSearchV1Facade : ServiceFacadeBase<CvSearchClient>
    {
        private readonly IJobSearchDefaultDataProvider _defaultDataProvider;
        private readonly IJobSearchEndpointProvider _endpointProvider;

        public CvSearchV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IJobSearchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IJobSearchEndpointProvider>();
        }

        public async Task<GetSearchTextResponseDto> SearchText(Guid identifier, int groupLimit, int pageNumber, int resultsPerPage, string searchString, string searchStringSecondary, Boolean? showOnlyEnrolled, int? kilometersFromGeoLocation, DateTime? updatedBefore, DateTime? updatedLaterThan, double? fromLatitude, double? fromLongitude, string closeToPostCodeIdentifier, string closeToDistrictName, IEnumerable<string> jobTargets, IEnumerable<string> jobTargetsWithEducation, IEnumerable<string> jobTargetsWithExperience, IEnumerable<string> jobTargetsWithoutEducation, IEnumerable<string> jobTargetsWithoutExperience, IEnumerable<string> qualifications, IEnumerable<EducationLevelTypeCodeList> educationLevels, IEnumerable<string> languages, IEnumerable<DriverLicenseTypeCodeList> driversLicenses, IEnumerable<string> districtNames, IEnumerable<string> jobConditions, IEnumerable<string> jobConditionsWorkStart, IEnumerable<string> jobConditionsWorkTime, IEnumerable<string> jobConditionsEmployment)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchTextAsync(identifier, groupLimit, pageNumber, resultsPerPage, searchString, searchStringSecondary, showOnlyEnrolled, kilometersFromGeoLocation, updatedBefore, updatedLaterThan, fromLatitude, fromLongitude, closeToPostCodeIdentifier, closeToDistrictName, jobTargets, jobTargetsWithEducation, jobTargetsWithExperience, jobTargetsWithoutEducation, jobTargetsWithoutExperience, qualifications, educationLevels, languages, driversLicenses, districtNames, jobConditions, jobConditionsWorkStart, jobConditionsWorkTime, jobConditionsEmployment, activeOrganisation, requestUserMetadata));
        }

        protected override CvSearchClient GetServiceClient(HttpClient httpClient) => new CvSearchClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, (OrganisationTypeCodeList)securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
