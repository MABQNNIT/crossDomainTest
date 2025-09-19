#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.CodeLists;
using Star.JobSearch.ClientApi.V1.CvPresentation;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvPresentationV1Facade : ServiceFacadeBase<CvPresentationClient>
    {
        private readonly IJobSearchDefaultDataProvider _defaultDataProvider;
        private readonly IJobSearchEndpointProvider _endpointProvider;

        public CvPresentationV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IJobSearchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IJobSearchEndpointProvider>();
        }

        public async Task CreateCvRestrictedAccessTo(CreateCvRestrictedAccessToRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateCvRestrictedAccessToAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateCvRestrictedAccessTo(Action<CreateCvRestrictedAccessToRequestDtoWrapper>? action = null)
        {
            CreateCvRestrictedAccessToRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateCvRestrictedAccessToInCvPresentationV1Facade();
            action?.Invoke(input);
            CreateCvRestrictedAccessToRequestDto body = input.Build();

            await CreateCvRestrictedAccessTo(body);
        }

        public class CreateCvRestrictedAccessToRequestDtoWrapper
        {
             public Guid? CvRestrictedAccessToIdentifier { get; set; }
             public CvRestrictedAccessToTypeCodeList CvRestrictedAccessToType { get; set; }
             public CvRestrictedAccessTypeCodeList CvRestrictedAccessType { get; set; }

             public CreateCvRestrictedAccessToRequestDto Build()
             {
                 return new CreateCvRestrictedAccessToRequestDto(CvRestrictedAccessToIdentifier, CvRestrictedAccessToType, CvRestrictedAccessType);
             }
        }

        public async Task DeleteCvRestrictedAccessTo(DeleteCvRestrictedAccessToRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteCvRestrictedAccessToAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteCvRestrictedAccessTo(Action<DeleteCvRestrictedAccessToRequestDtoWrapper>? action = null)
        {
            DeleteCvRestrictedAccessToRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteCvRestrictedAccessToInCvPresentationV1Facade();
            action?.Invoke(input);
            DeleteCvRestrictedAccessToRequestDto body = input.Build();

            await DeleteCvRestrictedAccessTo(body);
        }

        public class DeleteCvRestrictedAccessToRequestDtoWrapper
        {
             public Guid? CvRestrictedAccessToIdentifier { get; set; }
             public CvRestrictedAccessToTypeCodeList CvRestrictedAccessToType { get; set; }
             public CvRestrictedAccessTypeCodeList CvRestrictedAccessType { get; set; }

             public DeleteCvRestrictedAccessToRequestDto Build()
             {
                 return new DeleteCvRestrictedAccessToRequestDto(CvRestrictedAccessToIdentifier, CvRestrictedAccessToType, CvRestrictedAccessType);
             }
        }

        public async Task<GetCvElementSortRulesResponseDto> GetCvElementSortRules()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvElementSortRulesAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvNudgingTextResponseDto> GetCvNudgingTextByCvNudgingElementType(CvNudgingElementTypeCodeList cvNudgingElementTypeId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvNudgingTextByCvNudgingElementTypeAsync(civilRegistrationIdentifier, cvNudgingElementTypeId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvNudgingTextsResponseDto> GetCvNudgingTexts()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvNudgingTextsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvRestrictedAccessToResponseDto> GetCvRestrictedAccessTo()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvRestrictedAccessToAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEuresCountrySelectionsReponseDto> GetEuresCountrySelection()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEuresCountrySelectionAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateEuresCountrySelection(UpdateEuresSelectionsRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateEuresCountrySelectionAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateEuresCountrySelection(Action<UpdateEuresSelectionsRequestDtoWrapper>? action = null)
        {
            UpdateEuresSelectionsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateEuresCountrySelectionInCvPresentationV1Facade();
            action?.Invoke(input);
            UpdateEuresSelectionsRequestDto body = input.Build();

            await UpdateEuresCountrySelection(body);
        }

        public class UpdateEuresSelectionsRequestDtoWrapper
        {
             public ICollection<UpdateEuresSelectionDto> EuresCountrySelections { get; set; }

             public UpdateEuresSelectionsRequestDto Build()
             {
                 return new UpdateEuresSelectionsRequestDto(EuresCountrySelections);
             }
        }

        protected override CvPresentationClient GetServiceClient(HttpClient httpClient) => new CvPresentationClient(httpClient);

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
