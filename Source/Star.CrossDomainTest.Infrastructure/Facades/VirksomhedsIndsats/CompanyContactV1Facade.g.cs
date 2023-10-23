#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.CompanyContact;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CompanyContactV1Facade : ServiceFacadeBase<CompanyContactClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public CompanyContactV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<Guid> CreateCompanyContact(CreateCompanyContactRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateCompanyContactAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateCompanyContact(Action<CreateCompanyContactRequestDtoWrapper>? action = null)
        {
            CreateCompanyContactRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateCompanyContactInCompanyContactV1Facade();
            action?.Invoke(input);
            CreateCompanyContactRequestDto body = input.Build();

            return await CreateCompanyContact(body);
        }

        public class CreateCompanyContactRequestDtoWrapper
        {
             public string CvrNumber { get; set; }
             public string PNumber { get; set; }
             public CreateCompanyContactDto Contact { get; set; }

             public CreateCompanyContactRequestDto Build()
             {
                 return new CreateCompanyContactRequestDto(Contact, CvrNumber, PNumber);
             }
        }

        public async Task DeleteCompanyContact(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteCompanyContactAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetCompanyContactResponseDto> GetCompanyContact(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyContactAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCompanyContactByEmailResponseDto> GetCompanyContactByEmail(string email)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCompanyContactByEmailAsync(email, activeOrganisation, requestUserMetadata));
        }

        public async Task<SearchCompanyContactsResponseDto> SearchCompanyContacts(string email, string phoneNumber, Boolean? includeLockedCompanies)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchCompanyContactsAsync(email, phoneNumber, includeLockedCompanies, activeOrganisation, requestUserMetadata));
        }

        public async Task SetMainContact(SetMainContactRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.SetMainContactAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task SetMainContact(Action<SetMainContactRequestDtoWrapper>? action = null)
        {
            SetMainContactRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSetMainContactInCompanyContactV1Facade();
            action?.Invoke(input);
            SetMainContactRequestDto body = input.Build();

            await SetMainContact(body);
        }

        public class SetMainContactRequestDtoWrapper
        {
             public Guid CurrentMainContactId { get; set; }
             public Guid NewMainContactId { get; set; }

             public SetMainContactRequestDto Build()
             {
                 return new SetMainContactRequestDto(CurrentMainContactId, NewMainContactId);
             }
        }

        public async Task UpdateCompanyContact(Guid id, UpdateCompanyContactRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCompanyContactAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCompanyContact(Guid id, Action<UpdateCompanyContactRequestDtoWrapper>? action = null)
        {
            UpdateCompanyContactRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCompanyContactInCompanyContactV1Facade();
            action?.Invoke(input);
            UpdateCompanyContactRequestDto body = input.Build();

            await UpdateCompanyContact(id, body);
        }

        public class UpdateCompanyContactRequestDtoWrapper
        {
             public string PNumber { get; set; }
             public UpdateCompanyContactDto Contact { get; set; }

             public UpdateCompanyContactRequestDto Build()
             {
                 return new UpdateCompanyContactRequestDto(Contact, PNumber);
             }
        }

        protected override CompanyContactClient GetServiceClient(HttpClient httpClient) => new CompanyContactClient(httpClient);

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
