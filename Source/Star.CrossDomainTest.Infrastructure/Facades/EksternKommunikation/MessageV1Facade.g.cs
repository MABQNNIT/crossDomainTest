#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Message;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class MessageV1Facade : ServiceFacadeBase<MessageClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public MessageV1Facade(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task<GetAfsendteBeskederResponseDto> GetMessageDistribution(GetAfsendteBeskederRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetMessageDistributionAsync(activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetAfsendteBeskederResponseDto> GetMessageDistribution(Action<GetAfsendteBeskederRequestDtoWrapper>? action = null)
        {
            GetAfsendteBeskederRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetMessageDistributionInMessageV1Facade();
            action?.Invoke(input);
            GetAfsendteBeskederRequestDto body = input.Build();

            return await GetMessageDistribution(body);
        }

        public class GetAfsendteBeskederRequestDtoWrapper
        {
             public DateTime? From { get; set; }
             public DateTime? To { get; set; }
             public string CivilRegistrationIdentifier { get; set; }

             public GetAfsendteBeskederRequestDto Build()
             {
                 return new GetAfsendteBeskederRequestDto(CivilRegistrationIdentifier, From, To);
             }
        }

        protected override MessageClient GetServiceClient(HttpClient httpClient) => new MessageClient(httpClient);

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
