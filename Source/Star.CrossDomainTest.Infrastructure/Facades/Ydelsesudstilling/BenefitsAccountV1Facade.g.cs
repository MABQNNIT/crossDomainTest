#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.ClientApi.V1.BenefitsAccount;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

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
             public CreateBenefitsGradingDto BenefitsGrading { get; set; }
             public CreateReferentialPeriodDto ReferentialPeriod { get; set; }
             public CreateBenefitsRateDto BenefitsRate { get; set; }
             public CreateConsumptionDto Consumption { get; set; }
             public CreateBenefitsExpiryDto BenefitsExpiry { get; set; }
             public CreateEmploymentAccountDto EmploymentAccount { get; set; }
             public CreateRegradingAccountDto RegradingAccount { get; set; }
             public CreateSupplementalBenefitsAccountDto SupplementalBenefitsAccount { get; set; }
             public CreateQualifyingHoursDto QualifyingHours { get; set; }
             public CreateQualifyingHoursReportDto QualifyingHoursReport { get; set; }
             public CreateShorteningReportDto ShorteningReport { get; set; }
             public CreateGraduateHighRateConsumptionDto GraduateHighRateConsumption { get; set; }
             public CreateEmploymentBonusConsumptionDto EmploymentBonusConsumption { get; set; }

             public CreateBenefitsAccountRequestDto Build()
             {
                 return new CreateBenefitsAccountRequestDto(QualifyingHoursReport, EmploymentAccount, EmploymentBonusConsumption, ShorteningReport, BenefitsExpiry, BenefitsRate, Consumption, RegradingAccount, BenefitsGrading, QualifyingHours, NewGrading, ReferentialPeriod, SupplementalBenefitsAccount, GraduateHighRateConsumption);
             }
        }

        public async Task DeleteBenefitsAccount(string correctionComment)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteBenefitsAccountAsync(civilRegistrationIdentifier, correctionComment, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetFormerUFBenefitsAccountInfoResponseDto> GetFormerUnemploymentFundBenefitsAccountInfo(Guid indberetningIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFormerUnemploymentFundBenefitsAccountInfoAsync(civilRegistrationIdentifier, indberetningIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetHistoricalUnemploymentBenefitsAccountResponseDto> GetHistoricalUnemploymentBenefitsAccount(DateTime extractionTime)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHistoricalUnemploymentBenefitsAccountAsync(civilRegistrationIdentifier, extractionTime, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetUnemploymentBenefitsAccountInfoResponseDto> GetUnemploymentBenefitsAccountInfo()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetUnemploymentBenefitsAccountInfoAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateBenefitsAccount(UpdateBenefitsAccountRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateBenefitsAccountAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateBenefitsAccount(Action<UpdateBenefitsAccountRequestDtoWrapper>? action = null)
        {
            UpdateBenefitsAccountRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateBenefitsAccountInBenefitsAccountV1Facade();
            action?.Invoke(input);
            UpdateBenefitsAccountRequestDto body = input.Build();

            await UpdateBenefitsAccount(body);
        }

        public class UpdateBenefitsAccountRequestDtoWrapper
        {
             public UpdateReferentialPeriodDto ReferentialPeriod { get; set; }
             public UpdateConsumptionDto Consumption { get; set; }
             public UpdateBenefitsExpiryDto BenefitsExpiry { get; set; }
             public UpdateEmploymentAccountDto EmploymentAccount { get; set; }
             public UpdateRegradingAccountDto RegradingAccount { get; set; }
             public UpdateSupplementalBenefitsAccountDto SupplementalBenefitsAccount { get; set; }
             public UpdateQualifyingHoursDto QualifyingHours { get; set; }
             public UpdateGraduateHighRateConsumptionDto GraduateHighRateConsumption { get; set; }
             public UpdateEmploymentBonusConsumptionDto EmploymentBonusConsumption { get; set; }
             public UpdateCounterDisplayDto CounterDisplay { get; set; }

             public UpdateBenefitsAccountRequestDto Build()
             {
                 return new UpdateBenefitsAccountRequestDto(EmploymentAccount, EmploymentBonusConsumption, BenefitsExpiry, Consumption, RegradingAccount, QualifyingHours, ReferentialPeriod, SupplementalBenefitsAccount, CounterDisplay, GraduateHighRateConsumption);
             }
        }

        public async Task UpdateBenefitsRate(UpdateBenefitsRateDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateBenefitsRateAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateBenefitsRate(Action<UpdateBenefitsRateDtoWrapper>? action = null)
        {
            UpdateBenefitsRateDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateBenefitsRateInBenefitsAccountV1Facade();
            action?.Invoke(input);
            UpdateBenefitsRateDto body = input.Build();

            await UpdateBenefitsRate(body);
        }

        public class UpdateBenefitsRateDtoWrapper
        {
             public DateTime? RateValidFrom { get; set; }
             public RateBasisTypeCodeList RateBasisType { get; set; }
             public DateTime RegisterInformationTime { get; set; }
             public DateTime CalculationDate { get; set; }
             public double? CalculationBase { get; set; }
             public double? RatePerMonth { get; set; }
             public double? RatePerHour { get; set; }
             public DateTime InitialGradingDateOrdinaryBenefitsPeriod { get; set; }

             public UpdateBenefitsRateDto Build()
             {
                 return new UpdateBenefitsRateDto(CalculationBase, RateValidFrom, InitialGradingDateOrdinaryBenefitsPeriod, RatePerMonth, CalculationDate, RegisterInformationTime, RateBasisType, RatePerHour);
             }
        }

        public async Task UpdateCounterDisplay(UpdateCounterDisplayDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCounterDisplayAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCounterDisplay(Action<UpdateCounterDisplayDtoWrapper>? action = null)
        {
            UpdateCounterDisplayDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCounterDisplayInBenefitsAccountV1Facade();
            action?.Invoke(input);
            UpdateCounterDisplayDto body = input.Build();

            await UpdateCounterDisplay(body);
        }

        public class UpdateCounterDisplayDtoWrapper
        {
             public Boolean CounterDisplay { get; set; }

             public UpdateCounterDisplayDto Build()
             {
                 return new UpdateCounterDisplayDto(CounterDisplay);
             }
        }

        public async Task UpdateQualifyingHoursReport(UpdateQualifyingHoursReportDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateQualifyingHoursReportAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateQualifyingHoursReport(Action<UpdateQualifyingHoursReportDtoWrapper>? action = null)
        {
            UpdateQualifyingHoursReportDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateQualifyingHoursReportInBenefitsAccountV1Facade();
            action?.Invoke(input);
            UpdateQualifyingHoursReportDto body = input.Build();

            await UpdateQualifyingHoursReport(body);
        }

        public class UpdateQualifyingHoursReportDtoWrapper
        {
             public DateTime DecisionDate { get; set; }
             public string ExecutionMonth { get; set; }
             public int QualifyingHoursPeriodNumber { get; set; }
             public DateTime CalculationDate { get; set; }
             public double QualifyingHoursWithdrawalAmount { get; set; }

             public UpdateQualifyingHoursReportDto Build()
             {
                 return new UpdateQualifyingHoursReportDto(DecisionDate, ExecutionMonth, QualifyingHoursPeriodNumber, QualifyingHoursWithdrawalAmount, CalculationDate);
             }
        }

        public async Task UpdateShorteningReport(UpdateShorteningReportDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateShorteningReportAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateShorteningReport(Action<UpdateShorteningReportDtoWrapper>? action = null)
        {
            UpdateShorteningReportDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateShorteningReportInBenefitsAccountV1Facade();
            action?.Invoke(input);
            UpdateShorteningReportDto body = input.Build();

            await UpdateShorteningReport(body);
        }

        public class UpdateShorteningReportDtoWrapper
        {
             public DateTime DecisionDate { get; set; }
             public DateTime? ObsoletionDate { get; set; }
             public DateTime? ExecutionDate { get; set; }
             public DateTime RegisterInformationTime { get; set; }
             public DateTime CalculationDate { get; set; }

             public UpdateShorteningReportDto Build()
             {
                 return new UpdateShorteningReportDto(DecisionDate, ExecutionDate, ObsoletionDate, CalculationDate, RegisterInformationTime);
             }
        }

        protected override BenefitsAccountClient GetServiceClient(HttpClient httpClient) => new BenefitsAccountClient(httpClient);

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
