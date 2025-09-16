#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.EksterneData.CodeLists;
using Star.EksterneData.CodeLists;
using Star.EksterneData.ClientApi.V1.UnemploymentFund;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class UnemploymentFundV1Facade : ServiceFacadeBase<UnemploymentFundClient>
    {
        private readonly IEksterneDataDefaultDataProvider _defaultDataProvider;
        private readonly IEksterneDataEndpointProvider _endpointProvider;

        public UnemploymentFundV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksterneDataDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksterneDataEndpointProvider>();
        }

        public async Task CreateUnemploymentFundBranch(CreateUnemploymentFundBranchDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateUnemploymentFundBranchAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateUnemploymentFundBranch(Action<CreateUnemploymentFundBranchDtoWrapper>? action = null)
        {
            CreateUnemploymentFundBranchDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateUnemploymentFundBranchInUnemploymentFundV1Facade();
            action?.Invoke(input);
            CreateUnemploymentFundBranchDto body = input.Build();

            await CreateUnemploymentFundBranch(body);
        }

        public class CreateUnemploymentFundBranchDtoWrapper
        {
             public UnemploymentFundTypeCodeList UnemploymentFundType { get; set; }
             public int UnemploymentFundBranchCode { get; set; }
             public string UnemploymentFundBranchName { get; set; }
             public DateTime UnemploymentFundBranchEstablishmentDate { get; set; }

             public CreateUnemploymentFundBranchDto Build()
             {
                 return new CreateUnemploymentFundBranchDto(UnemploymentFundBranchCode, UnemploymentFundBranchName, UnemploymentFundType, UnemploymentFundBranchEstablishmentDate);
             }
        }

        public async Task<GetUnemploymentFundBranchDto> GetUnemploymentFundBranch(int unemploymentFundBranchCode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetUnemploymentFundBranchAsync(unemploymentFundBranchCode, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetUnemploymentFundBranchRelationsResponseDto> GetUnemploymentFundBranchRelation()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetUnemploymentFundBranchRelationAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetUnemploymentFundInformationDto> GetUnemploymentFundInformation(int unemploymentFundCode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetUnemploymentFundInformationAsync(unemploymentFundCode, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetUnemploymentFundListDto> GetUnemploymentFundList()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetUnemploymentFundListAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateUnemploymentFundBranch(UpdateUnemploymentFundBranchDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateUnemploymentFundBranchAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateUnemploymentFundBranch(Action<UpdateUnemploymentFundBranchDtoWrapper>? action = null)
        {
            UpdateUnemploymentFundBranchDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateUnemploymentFundBranchInUnemploymentFundV1Facade();
            action?.Invoke(input);
            UpdateUnemploymentFundBranchDto body = input.Build();

            await UpdateUnemploymentFundBranch(body);
        }

        public class UpdateUnemploymentFundBranchDtoWrapper
        {
             public UnemploymentFundTypeCodeList UnemploymentFundType { get; set; }
             public int UnemploymentFundBranchCode { get; set; }
             public string UnemploymentFundBranchName { get; set; }
             public DateTime? UnemploymentFundBranchDisestablishmentDate { get; set; }
             public string Comment { get; set; }

             public UpdateUnemploymentFundBranchDto Build()
             {
                 return new UpdateUnemploymentFundBranchDto(UnemploymentFundBranchCode, UnemploymentFundBranchName, UnemploymentFundType, Comment, UnemploymentFundBranchDisestablishmentDate);
             }
        }

        public async Task UpdateUnemploymentFundInformation(int unemploymentFundCode, UpdateUnemploymentFundInformationDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateUnemploymentFundInformationAsync(unemploymentFundCode, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateUnemploymentFundInformation(int unemploymentFundCode, Action<UpdateUnemploymentFundInformationDtoWrapper>? action = null)
        {
            UpdateUnemploymentFundInformationDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateUnemploymentFundInformationInUnemploymentFundV1Facade();
            action?.Invoke(input);
            UpdateUnemploymentFundInformationDto body = input.Build();

            await UpdateUnemploymentFundInformation(unemploymentFundCode, body);
        }

        public class UpdateUnemploymentFundInformationDtoWrapper
        {
             public UnemploymentFundInformationDto UnemploymentFundInformation { get; set; }

             public UpdateUnemploymentFundInformationDto Build()
             {
                 return new UpdateUnemploymentFundInformationDto(UnemploymentFundInformation);
             }
        }

        protected override UnemploymentFundClient GetServiceClient(HttpClient httpClient) => new UnemploymentFundClient(httpClient);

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
