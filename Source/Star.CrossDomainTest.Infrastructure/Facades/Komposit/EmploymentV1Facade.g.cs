#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Komposit.ClientApi.Shared;
using Star.Komposit.ClientApi.V1.Employment;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Komposit
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EmploymentV1Facade : ServiceFacadeBase<EmploymentClient>
    {
        private readonly IKompositDefaultDataProvider _defaultDataProvider;
        private readonly IKompositEndpointProvider _endpointProvider;

        public EmploymentV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IKompositDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IKompositEndpointProvider>();
        }

        public async Task<Guid> CreateEmployment(CreateEmploymentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateEmploymentAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateEmployment(Action<CreateEmploymentRequestDtoWrapper>? action = null)
        {
            CreateEmploymentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEmploymentInEmploymentV1Facade();
            action?.Invoke(input);
            CreateEmploymentRequestDto body = input.Build();

            return await CreateEmployment(body);
        }

        public class CreateEmploymentRequestDtoWrapper
        {
             public EmploymentTypeCodeList EmploymentType { get; set; }
             public string Company { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }

             public CreateEmploymentRequestDto Build()
             {
                 return new CreateEmploymentRequestDto(Company, EmploymentType, EndDate, StartDate);
             }
        }

        public async Task DeleteEmployment(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteEmploymentAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetEmploymentResponseDto> GetEmployment(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEmploymentAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateEmployment(UpdateEmploymentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateEmploymentAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateEmployment(Action<UpdateEmploymentRequestDtoWrapper>? action = null)
        {
            UpdateEmploymentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateEmploymentInEmploymentV1Facade();
            action?.Invoke(input);
            UpdateEmploymentRequestDto body = input.Build();

            await UpdateEmployment(body);
        }

        public class UpdateEmploymentRequestDtoWrapper
        {
             public Guid ExternalIdentifier { get; set; }
             public EmploymentTypeCodeList EmploymentType { get; set; }
             public string Company { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }

             public UpdateEmploymentRequestDto Build()
             {
                 return new UpdateEmploymentRequestDto(Company, EmploymentType, EndDate, ExternalIdentifier, StartDate);
             }
        }

        protected override EmploymentClient GetServiceClient(HttpClient httpClient) => new EmploymentClient(httpClient);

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
