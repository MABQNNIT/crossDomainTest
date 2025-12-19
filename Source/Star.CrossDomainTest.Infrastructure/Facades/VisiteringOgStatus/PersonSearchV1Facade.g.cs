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
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V1.PersonSearch;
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
    public partial class PersonSearchV1Facade : ServiceFacadeBase<PersonSearchClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public PersonSearchV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<FindPersonResponseDto> FindPerson(FindPersonRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.FindPersonAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<FindPersonResponseDto> FindPerson(Action<FindPersonRequestDtoWrapper>? action = null)
        {
            FindPersonRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForFindPersonInPersonSearchV1Facade();
            action?.Invoke(input);
            FindPersonRequestDto body = input.Build();

            return await FindPerson(body);
        }

        public class FindPersonRequestDtoWrapper
        {
             public string SearchTerm { get; set; }
             public int QualityMinimum { get; set; }
             public SearchFilterDto SearchFilter { get; set; }

             public FindPersonRequestDto Build()
             {
                 return new FindPersonRequestDto(QualityMinimum, SearchFilter, SearchTerm);
             }
        }

        public async Task<PersonAdvancedSearchResponseDto> GetPersonAdvancedSearch(PersonAdvancedSearchRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.GetPersonAdvancedSearchAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<PersonAdvancedSearchResponseDto> GetPersonAdvancedSearch(Action<PersonAdvancedSearchRequestDtoWrapper>? action = null)
        {
            PersonAdvancedSearchRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetPersonAdvancedSearchInPersonSearchV1Facade();
            action?.Invoke(input);
            PersonAdvancedSearchRequestDto body = input.Build();

            return await GetPersonAdvancedSearch(body);
        }

        public class PersonAdvancedSearchRequestDtoWrapper
        {
             public int? JobCenterCode { get; set; }
             public Boolean? Enrollment { get; set; }
             public ContactGroupTypeCodeList? ContactGroupType { get; set; }
             public ClientCategoryTypeCodeList? ClientCategoryType { get; set; }
             public PersonCategoryTypeCodeList? PersonCategoryType { get; set; }
             public Boolean? HasNoAbsence { get; set; }
             public AbsenceTypeCodeList? AbsenceType { get; set; }
             public int? UnemploymentFund { get; set; }
             public Boolean? Insured { get; set; }
             public Boolean? IsInRehabilitation { get; set; }
             public Boolean? HasBenefitsGrading { get; set; }
             public HasNoContactGroupTypeCodeList? HasNoContactGroup { get; set; }
             public int NumberOfRows { get; set; }
             public DateTime? AgeFromDate { get; set; }
             public DateTime? AgeToDate { get; set; }
             public PersonCivilRegistrationStatusTypeCodeList? PersonCivilRegistrationStatusType { get; set; }

             public PersonAdvancedSearchRequestDto Build()
             {
                 return new PersonAdvancedSearchRequestDto(UnemploymentFund, NumberOfRows, IsInRehabilitation, Insured, AbsenceType, HasBenefitsGrading, HasNoContactGroup, HasNoAbsence, JobCenterCode, ContactGroupType, PersonCategoryType, PersonCivilRegistrationStatusType, AgeToDate, AgeFromDate, ClientCategoryType, Enrollment);
             }
        }

        protected override PersonSearchClient GetServiceClient(HttpClient httpClient) => new PersonSearchClient(httpClient);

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
