#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.JobAdApprovalIllegalWord;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdApprovalIllegalWordV1Facade : ServiceFacadeBase<JobAdApprovalIllegalWordClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobAdApprovalIllegalWordV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task DeleteIllegalWord(int id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteIllegalWordAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetIllegalWordsResponseDto> GetIllegalWords()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIllegalWordsAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task SaveIllegalWord(SaveIllegalWordRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SaveIllegalWordAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SaveIllegalWord(Action<SaveIllegalWordRequestDtoWrapper>? action = null)
        {
            SaveIllegalWordRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSaveIllegalWordInJobAdApprovalIllegalWordV1Facade();
            action?.Invoke(input);
            SaveIllegalWordRequestDto body = input.Build();

            await SaveIllegalWord(body);
        }

        public class SaveIllegalWordRequestDtoWrapper
        {
             public SaveIllegalWordDto IllegalWord { get; set; }

             public SaveIllegalWordRequestDto Build()
             {
                 return new SaveIllegalWordRequestDto(IllegalWord);
             }
        }

        public async Task UpdateIllegalWord(UpdateIllegalWordRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateIllegalWordAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateIllegalWord(Action<UpdateIllegalWordRequestDtoWrapper>? action = null)
        {
            UpdateIllegalWordRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateIllegalWordInJobAdApprovalIllegalWordV1Facade();
            action?.Invoke(input);
            UpdateIllegalWordRequestDto body = input.Build();

            await UpdateIllegalWord(body);
        }

        public class UpdateIllegalWordRequestDtoWrapper
        {
             public UpdateIllegalWordDto IllegalWord { get; set; }

             public UpdateIllegalWordRequestDto Build()
             {
                 return new UpdateIllegalWordRequestDto(IllegalWord);
             }
        }

        protected override JobAdApprovalIllegalWordClient GetServiceClient(HttpClient httpClient) => new JobAdApprovalIllegalWordClient(httpClient);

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
