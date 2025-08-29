#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.ContactPerson;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class ContactPersonV1Facade : ServiceFacadeBase<ContactPersonClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public ContactPersonV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<CreateContactPersonResponseDto> CreateContactPerson(CreateContactPersonRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateContactPersonAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateContactPersonResponseDto> CreateContactPerson(Action<CreateContactPersonRequestDtoWrapper>? action = null)
        {
            CreateContactPersonRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateContactPersonInContactPersonV1Facade();
            action?.Invoke(input);
            CreateContactPersonRequestDto body = input.Build();

            return await CreateContactPerson(body);
        }

        public class CreateContactPersonRequestDtoWrapper
        {
             public ContactPersonDto ContactPerson { get; set; }
             public Guid? Id { get; set; }

             public CreateContactPersonRequestDto Build()
             {
                 return new CreateContactPersonRequestDto(Id, ContactPerson);
             }
        }

        public async Task DeleteContactPerson(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteContactPersonAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetContactPersonResponseDto> GetContactPerson(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetContactPersonAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetContactPersonByProfessionalUuidResponseDto> GetContactPersonByProfessionalUuid(Guid professionalUuid)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetContactPersonByProfessionalUuidAsync(professionalUuid, activeOrganisation, requestUserMetadata));
        }

        public async Task<SearchContactPersonsResponseDto> SearchContactPersons(string name, string phoneNumber, string emailAddress, string cvrNumber, string pNumber, int? pageSize, int? pageNumber)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchContactPersonsAsync(name, phoneNumber, emailAddress, cvrNumber, pNumber, pageSize, pageNumber, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateContactPerson(Guid id, UpdateContactPersonRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateContactPersonAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateContactPerson(Guid id, Action<UpdateContactPersonRequestDtoWrapper>? action = null)
        {
            UpdateContactPersonRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateContactPersonInContactPersonV1Facade();
            action?.Invoke(input);
            UpdateContactPersonRequestDto body = input.Build();

            await UpdateContactPerson(id, body);
        }

        public class UpdateContactPersonRequestDtoWrapper
        {
             public ContactPersonDto ContactPerson { get; set; }

             public UpdateContactPersonRequestDto Build()
             {
                 return new UpdateContactPersonRequestDto(ContactPerson);
             }
        }

        protected override ContactPersonClient GetServiceClient(HttpClient httpClient) => new ContactPersonClient(httpClient);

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
