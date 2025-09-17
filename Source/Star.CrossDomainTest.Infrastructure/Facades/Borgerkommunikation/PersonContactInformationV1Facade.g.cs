#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.ClientApi.V1.PersonContactInformation;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerkommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonContactInformationV1Facade : ServiceFacadeBase<PersonContactInformationClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public PersonContactInformationV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task CreatePersonContactData(CreatePersonContactDataDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreatePersonContactDataAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreatePersonContactData(Action<CreatePersonContactDataDtoWrapper>? action = null)
        {
            CreatePersonContactDataDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreatePersonContactDataInPersonContactInformationV1Facade();
            action?.Invoke(input);
            CreatePersonContactDataDto body = input.Build();

            await CreatePersonContactData(body);
        }

        public class CreatePersonContactDataDtoWrapper
        {
             public ICollection<PersonContactDataDto> PersonContactData { get; set; }

             public CreatePersonContactDataDto Build()
             {
                 return new CreatePersonContactDataDto(PersonContactData);
             }
        }

        public async Task<GetContactInformationForPersonResponseDto> GetContactInformationForPerson()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetContactInformationForPersonAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetContactInformationResponseDto> GetPersonByEmailAddress(string emailAddressIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonByEmailAddressAsync(emailAddressIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetContactInformationResponseDto> GetPersonByMobilePhone(string mobilePhoneIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonByMobilePhoneAsync(mobilePhoneIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override PersonContactInformationClient GetServiceClient(HttpClient httpClient) => new PersonContactInformationClient(httpClient);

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
