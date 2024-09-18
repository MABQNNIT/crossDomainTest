#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.JobAdApprovalFurtherProcessingTemplate;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdApprovalFurtherProcessingTemplateV1Facade : ServiceFacadeBase<JobAdApprovalFurtherProcessingTemplateClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobAdApprovalFurtherProcessingTemplateV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task DeleteFurtherProcessingTemplate(int id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteFurtherProcessingTemplateAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetFurtherProcessingTemplatesResponseDto> GetFurtherProcessingTemplates()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFurtherProcessingTemplatesAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task SaveFurtherProcessingTemplate(SaveFurtherProcessingTemplateRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SaveFurtherProcessingTemplateAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SaveFurtherProcessingTemplate(Action<SaveFurtherProcessingTemplateRequestDtoWrapper>? action = null)
        {
            SaveFurtherProcessingTemplateRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSaveFurtherProcessingTemplateInJobAdApprovalFurtherProcessingTemplateV1Facade();
            action?.Invoke(input);
            SaveFurtherProcessingTemplateRequestDto body = input.Build();

            await SaveFurtherProcessingTemplate(body);
        }

        public class SaveFurtherProcessingTemplateRequestDtoWrapper
        {
             public SaveFurtherProcessingTemplateDto FurtherProcessingTemplate { get; set; }

             public SaveFurtherProcessingTemplateRequestDto Build()
             {
                 return new SaveFurtherProcessingTemplateRequestDto(FurtherProcessingTemplate);
             }
        }

        public async Task UpdateFurtherProcessingTemplate(UpdateFurtherProcessingTemplateRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateFurtherProcessingTemplateAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateFurtherProcessingTemplate(Action<UpdateFurtherProcessingTemplateRequestDtoWrapper>? action = null)
        {
            UpdateFurtherProcessingTemplateRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateFurtherProcessingTemplateInJobAdApprovalFurtherProcessingTemplateV1Facade();
            action?.Invoke(input);
            UpdateFurtherProcessingTemplateRequestDto body = input.Build();

            await UpdateFurtherProcessingTemplate(body);
        }

        public class UpdateFurtherProcessingTemplateRequestDtoWrapper
        {
             public UpdateFurtherProcessingTemplateDto FurtherProcessingTemplate { get; set; }

             public UpdateFurtherProcessingTemplateRequestDto Build()
             {
                 return new UpdateFurtherProcessingTemplateRequestDto(FurtherProcessingTemplate);
             }
        }

        protected override JobAdApprovalFurtherProcessingTemplateClient GetServiceClient(HttpClient httpClient) => new JobAdApprovalFurtherProcessingTemplateClient(httpClient);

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
