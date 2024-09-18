#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.CompanyContact;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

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

        public async Task<Guid> CreateContact(CreateContactRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateContactAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateContact(Action<CreateContactRequestDtoWrapper>? action = null)
        {
            CreateContactRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateContactInCompanyContactV1Facade();
            action?.Invoke(input);
            CreateContactRequestDto body = input.Build();

            return await CreateContact(body);
        }

        public class CreateContactRequestDtoWrapper
        {
             public string CvrNumber { get; set; }
             public string PNumber { get; set; }
             public ContactCreateDto Contact { get; set; }

             public CreateContactRequestDto Build()
             {
                 return new CreateContactRequestDto(Contact, CvrNumber, PNumber);
             }
        }

        public async Task DeleteContact(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteContactAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetContactResponseDto> GetContact(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetContactAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetContactByEmailResponseDto> GetContactByEmail(string email)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetContactByEmailAsync(email, activeOrganisation, requestUserMetadata));
        }

        public async Task<SearchContactsResponseDto> SearchContacts(string email, string phoneNumber, Boolean? includeLockedCompanies)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchContactsAsync(email, phoneNumber, includeLockedCompanies, activeOrganisation, requestUserMetadata));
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

        public async Task UpdateContact(Guid id, UpdateContactRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateContactAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateContact(Guid id, Action<UpdateContactRequestDtoWrapper>? action = null)
        {
            UpdateContactRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateContactInCompanyContactV1Facade();
            action?.Invoke(input);
            UpdateContactRequestDto body = input.Build();

            await UpdateContact(id, body);
        }

        public class UpdateContactRequestDtoWrapper
        {
             public string PNumber { get; set; }
             public ContactUpdateDto Contact { get; set; }

             public UpdateContactRequestDto Build()
             {
                 return new UpdateContactRequestDto(Contact, PNumber);
             }
        }

        protected override CompanyContactClient GetServiceClient(HttpClient httpClient) => new CompanyContactClient(httpClient);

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
