#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.Emailskabelon;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EmailskabelonV1Facade : ServiceFacadeBase<EmailskabelonClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public EmailskabelonV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task CreateEmailskabelon(CreateEmailskabelonRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateEmailskabelonAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateEmailskabelon(Action<CreateEmailskabelonRequestDtoWrapper>? action = null)
        {
            CreateEmailskabelonRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEmailskabelonInEmailskabelonV1Facade();
            action?.Invoke(input);
            CreateEmailskabelonRequestDto body = input.Build();

            await CreateEmailskabelon(body);
        }

        public class CreateEmailskabelonRequestDtoWrapper
        {
             public EmailskabelonDto Skabelon { get; set; }

             public CreateEmailskabelonRequestDto Build()
             {
                 return new CreateEmailskabelonRequestDto(Skabelon);
             }
        }

        public async Task DeleteEmailskabelon(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteEmailskabelonAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetEmailskabelonResponseDto> GetEmailskabelon(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEmailskabelonAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetEmailskabelonerResponseDto> GetEmailskabeloner()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEmailskabelonerAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateEmailskabelon(Guid id, UpdateEmailskabelonRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateEmailskabelonAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateEmailskabelon(Guid id, Action<UpdateEmailskabelonRequestDtoWrapper>? action = null)
        {
            UpdateEmailskabelonRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateEmailskabelonInEmailskabelonV1Facade();
            action?.Invoke(input);
            UpdateEmailskabelonRequestDto body = input.Build();

            await UpdateEmailskabelon(id, body);
        }

        public class UpdateEmailskabelonRequestDtoWrapper
        {
             public EmailskabelonDto Skabelon { get; set; }

             public UpdateEmailskabelonRequestDto Build()
             {
                 return new UpdateEmailskabelonRequestDto(Skabelon);
             }
        }

        protected override EmailskabelonClient GetServiceClient(HttpClient httpClient) => new EmailskabelonClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.ImpersonatedAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.ImpersonatedAuthority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.CallingAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.CallingAuthority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Caller.CallerType, securityContext.Caller.Email, securityContext.Caller.Identifier, securityContext.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
