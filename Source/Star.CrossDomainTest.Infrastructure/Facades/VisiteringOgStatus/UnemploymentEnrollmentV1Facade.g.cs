#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VisiteringOgStatus.ClientApi.Shared;
using Star.VisiteringOgStatus.ClientApi.V1.UnemploymentEnrollment;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class UnemploymentEnrollmentV1Facade : ServiceFacadeBase<UnemploymentEnrollmentClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public UnemploymentEnrollmentV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateUnemploymentEnrollment(CreateTilmeldingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateUnemploymentEnrollmentAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateUnemploymentEnrollment(Action<CreateTilmeldingRequestDtoWrapper>? action = null)
        {
            CreateTilmeldingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateUnemploymentEnrollmentInUnemploymentEnrollmentV1Facade();
            action?.Invoke(input);
            CreateTilmeldingRequestDto body = input.Build();

            return await CreateUnemploymentEnrollment(body);
        }

        public class CreateTilmeldingRequestDtoWrapper
        {
             public int ClientCategoryTypeIdentifier { get; set; }
             public DateTime EnrollmentDate { get; set; }
             public int Ledighedsgrad { get; set; }
             public ICollection<Profession> StillingsBetegnelser { get; set; }

             public CreateTilmeldingRequestDto Build()
             {
                 return new CreateTilmeldingRequestDto(ClientCategoryTypeIdentifier, EnrollmentDate, Ledighedsgrad, StillingsBetegnelser);
             }
        }

        protected override UnemploymentEnrollmentClient GetServiceClient(HttpClient httpClient) => new UnemploymentEnrollmentClient(httpClient);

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
