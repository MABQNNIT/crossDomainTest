#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Borgerkommunikation.ClientApi.V5.BorgerkommunikationStatus;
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
    public partial class BorgerkommunikationStatusV5Facade : ServiceFacadeBase<BorgerkommunikationStatusClient>
    {
        private readonly IBorgerkommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerkommunikationEndpointProvider _endpointProvider;

        public BorgerkommunikationStatusV5Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerkommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerkommunikationEndpointProvider>();
        }

        public async Task<GetAddressHistoryResponseDto> GetAddressHistory()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAddressHistoryAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetPersonKommunikationStatusResponseDto> GetPersonKommunikationStatus(Boolean? personstatusstruktur, Boolean? personkommentarer, Boolean? gaesteadgang, Boolean? personnummerHistorik, Boolean? adresse, Boolean? midlertidigAdresse, Boolean? boernUnder18, Boolean? andenaktoerhenvisning, Boolean? personFagprofessionelKontakt, Boolean? kontaktinformation, Boolean? akasseinformation, Boolean? huskeservice, Boolean? persongruppemarkeringer)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetPersonKommunikationStatusAsync(civilRegistrationIdentifier, personstatusstruktur, personkommentarer, gaesteadgang, personnummerHistorik, adresse, midlertidigAdresse, boernUnder18, andenaktoerhenvisning, personFagprofessionelKontakt, kontaktinformation, akasseinformation, huskeservice, persongruppemarkeringer, activeOrganisation, requestUserMetadata));
        }

        protected override BorgerkommunikationStatusClient GetServiceClient(HttpClient httpClient) => new BorgerkommunikationStatusClient(httpClient);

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
