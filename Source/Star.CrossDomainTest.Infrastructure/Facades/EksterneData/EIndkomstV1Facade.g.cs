#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksterneData.ClientApi.Shared;
using Star.EksterneData.ClientApi.V1.EIndkomst;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EIndkomstV1Facade : ServiceFacadeBase<EIndkomstClient>
    {
        private readonly IEksterneDataDefaultDataProvider _defaultDataProvider;
        private readonly IEksterneDataEndpointProvider _endpointProvider;

        public EIndkomstV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksterneDataDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksterneDataEndpointProvider>();
        }

        public async Task<GetCitizenAnnualReportResponseDto> GetCitizenAnnualReport(int incomeYear)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCitizenAnnualReportAsync(civilRegistrationIdentifier, incomeYear, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCitizenDetailedIncomeResponseDto> GetCitizenDetailedIncome(int incomeYear, int startMonth, int endMonth, IEnumerable<string> oplIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCitizenDetailedIncomeAsync(civilRegistrationIdentifier, incomeYear, startMonth, endMonth, oplIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCitizenIncomeResponseDto> GetCitizenIncome(int incomeYear, int startMonth, int endMonth)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCitizenIncomeAsync(civilRegistrationIdentifier, incomeYear, startMonth, endMonth, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCitizenSummarizedIncomeResponseDto> GetCitizenSummarizedIncome(int incomeYear, int startMonth, int endMonth)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCitizenSummarizedIncomeAsync(civilRegistrationIdentifier, incomeYear, startMonth, endMonth, activeOrganisation, requestUserMetadata));
        }

        protected override EIndkomstClient GetServiceClient(HttpClient httpClient) => new EIndkomstClient(httpClient);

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
