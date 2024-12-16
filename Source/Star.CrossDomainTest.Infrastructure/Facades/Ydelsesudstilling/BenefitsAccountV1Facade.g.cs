#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Ydelsesudstilling.ClientApi.Shared;
using Star.Ydelsesudstilling.ClientApi.V1.BenefitsAccount;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BenefitsAccountV1Facade : ServiceFacadeBase<BenefitsAccountClient>
    {
        private readonly IYdelsesudstillingDefaultDataProvider _defaultDataProvider;
        private readonly IYdelsesudstillingEndpointProvider _endpointProvider;

        public BenefitsAccountV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IYdelsesudstillingDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IYdelsesudstillingEndpointProvider>();
        }

        public async Task CreateBenefitsAccount(CreateBenefitsAccountRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateBenefitsAccountAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateBenefitsAccount(Action<CreateBenefitsAccountRequestDtoWrapper>? action = null)
        {
            CreateBenefitsAccountRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateBenefitsAccountInBenefitsAccountV1Facade();
            action?.Invoke(input);
            CreateBenefitsAccountRequestDto body = input.Build();

            await CreateBenefitsAccount(body);
        }

        public class CreateBenefitsAccountRequestDtoWrapper
        {
             public Boolean NewGrading { get; set; }
             public BenefitsGradingDto BenefitsGrading { get; set; }
             public ReferentialPeriodDto ReferentialPeriod { get; set; }
             public BenefitsRateDto BenefitsRate { get; set; }
             public ConsumptionDto Consumption { get; set; }
             public BenefitsExpiryDto BenefitsExpiry { get; set; }
             public EmploymentAccountDto EmploymentAccount { get; set; }
             public RegradingAccountDto RegradingAccount { get; set; }
             public SupplementalBenefitsAccountDto SupplementalBenefitsAccount { get; set; }
             public QualifyingHoursDto QualifyingHours { get; set; }
             public QualifyingHoursReportDto QualifyingHoursReport { get; set; }
             public ShorteningReportDto ShorteningReport { get; set; }
             public GraduateHighRateConsumptionDto GraduateHighRateConsumption { get; set; }
             public EmploymentBonusConsumptionDto EmploymentBonusConsumption { get; set; }

             public CreateBenefitsAccountRequestDto Build()
             {
                 return new CreateBenefitsAccountRequestDto(QualifyingHoursReport, EmploymentAccount, EmploymentBonusConsumption, ShorteningReport, BenefitsExpiry, BenefitsRate, Consumption, RegradingAccount, BenefitsGrading, QualifyingHours, NewGrading, ReferentialPeriod, SupplementalBenefitsAccount, GraduateHighRateConsumption);
             }
        }

        protected override BenefitsAccountClient GetServiceClient(HttpClient httpClient) => new BenefitsAccountClient(httpClient);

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
