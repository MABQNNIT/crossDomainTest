#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksterneData.ClientApi.Shared;
using Star.EksterneData.ClientApi.V1.Employment;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EmploymentV1Facade : ServiceFacadeBase<EmploymentClient>
    {
        private readonly IEksterneDataDefaultDataProvider _defaultDataProvider;
        private readonly IEksterneDataEndpointProvider _endpointProvider;

        public EmploymentV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksterneDataDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksterneDataEndpointProvider>();
        }

        public async Task<Guid> CreateEmployment(string x_requestId, CreateEmploymentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.CreateEmploymentAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, x_requestId, body));
        }

        public async Task<Guid> CreateEmployment(string x_requestId, Action<CreateEmploymentRequestDtoWrapper>? action = null)
        {
            CreateEmploymentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEmploymentInEmploymentV1Facade();
            action?.Invoke(input);
            CreateEmploymentRequestDto body = input.Build();

            return await CreateEmployment(x_requestId, body);
        }

        public class CreateEmploymentRequestDtoWrapper
        {
             public EmploymentTypeCodeList EmploymentType { get; set; }
             public string Company { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public IDictionary<string, Object> AdditionalProperties { get; set; }

             public CreateEmploymentRequestDto Build()
             {
                 return new CreateEmploymentRequestDto(Company, EmploymentType, EndDate, StartDate);
             }
        }

        public async Task DeleteEmployment(Guid externalIdentifier, string x_requestId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            await Execute(x => x.DeleteEmploymentAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata, x_requestId));
        }

        public async Task<GetEmploymentResponseDto> GetEmployment(Guid externalIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEmploymentAsync(civilRegistrationIdentifier, externalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateEmployment(string x_requestId, UpdateEmploymentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            await Execute(x => x.UpdateEmploymentAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, x_requestId, body));
        }

        public async Task UpdateEmployment(string x_requestId, Action<UpdateEmploymentRequestDtoWrapper>? action = null)
        {
            UpdateEmploymentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateEmploymentInEmploymentV1Facade();
            action?.Invoke(input);
            UpdateEmploymentRequestDto body = input.Build();

            await UpdateEmployment(x_requestId, body);
        }

        public class UpdateEmploymentRequestDtoWrapper
        {
             public Guid ExternalIdentifier { get; set; }
             public EmploymentTypeCodeList EmploymentType { get; set; }
             public string Company { get; set; }
             public DateTime StartDate { get; set; }
             public DateTime? EndDate { get; set; }
             public IDictionary<string, Object> AdditionalProperties { get; set; }

             public UpdateEmploymentRequestDto Build()
             {
                 return new UpdateEmploymentRequestDto(Company, EmploymentType, EndDate, ExternalIdentifier, StartDate);
             }
        }

        protected override EmploymentClient GetServiceClient(HttpClient httpClient) => new EmploymentClient(httpClient);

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
