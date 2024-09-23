#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.EmailTemplate;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EmailTemplateV1Facade : ServiceFacadeBase<EmailTemplateClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public EmailTemplateV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task CreateEmailTemplate(CreateEmailTemplateRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateEmailTemplateAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateEmailTemplate(Action<CreateEmailTemplateRequestDtoWrapper>? action = null)
        {
            CreateEmailTemplateRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEmailTemplateInEmailTemplateV1Facade();
            action?.Invoke(input);
            CreateEmailTemplateRequestDto body = input.Build();

            await CreateEmailTemplate(body);
        }

        public class CreateEmailTemplateRequestDtoWrapper
        {
             public EmailTemplateDto EmailTemplate { get; set; }

             public CreateEmailTemplateRequestDto Build()
             {
                 return new CreateEmailTemplateRequestDto(EmailTemplate);
             }
        }

        public async Task DeleteEmailTemplate(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteEmailTemplateAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetEmailTemplateResponseDto> GetEmailTemplate(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEmailTemplateAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEmailTemplatesResponseDto> GetEmailTemplates()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEmailTemplatesAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateEmailTemplate(Guid id, UpdateEmailTemplateRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateEmailTemplateAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateEmailTemplate(Guid id, Action<UpdateEmailTemplateRequestDtoWrapper>? action = null)
        {
            UpdateEmailTemplateRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateEmailTemplateInEmailTemplateV1Facade();
            action?.Invoke(input);
            UpdateEmailTemplateRequestDto body = input.Build();

            await UpdateEmailTemplate(id, body);
        }

        public class UpdateEmailTemplateRequestDtoWrapper
        {
             public EmailTemplateDto EmailTemplate { get; set; }

             public UpdateEmailTemplateRequestDto Build()
             {
                 return new UpdateEmailTemplateRequestDto(EmailTemplate);
             }
        }

        protected override EmailTemplateClient GetServiceClient(HttpClient httpClient) => new EmailTemplateClient(httpClient);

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
