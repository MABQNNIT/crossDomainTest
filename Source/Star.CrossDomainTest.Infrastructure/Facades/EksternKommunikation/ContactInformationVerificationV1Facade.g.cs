#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.ContactInformationVerification;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class ContactInformationVerificationV1Facade : ServiceFacadeBase<ContactInformationVerificationClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public ContactInformationVerificationV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task CreateVerificationCode(CreateVerificationCodeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateVerificationCodeAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateVerificationCode(Action<CreateVerificationCodeRequestDtoWrapper>? action = null)
        {
            CreateVerificationCodeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateVerificationCodeInContactInformationVerificationV1Facade();
            action?.Invoke(input);
            CreateVerificationCodeRequestDto body = input.Build();

            await CreateVerificationCode(body);
        }

        public class CreateVerificationCodeRequestDtoWrapper
        {
             public string Email { get; set; }

             public CreateVerificationCodeRequestDto Build()
             {
                 return new CreateVerificationCodeRequestDto(Email);
             }
        }

        public async Task<Boolean> GetVerifyVerificationCode(string email, string verificationCode)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetVerifyVerificationCodeAsync(email, civilRegistrationIdentifier, verificationCode, activeOrganisation, requestUserMetadata));
        }

        protected override ContactInformationVerificationClient GetServiceClient(HttpClient httpClient) => new ContactInformationVerificationClient(httpClient);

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
