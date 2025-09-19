#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.EksternKommunikation.CodeLists;
using Star.EksternKommunikation.ClientApi.V1.Beskedtype;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BeskedtypeV1Facade : ServiceFacadeBase<BeskedtypeClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public BeskedtypeV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task CreateDistributionsstrategi(CreateDistributionsstrategiRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateDistributionsstrategiAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateDistributionsstrategi(Action<CreateDistributionsstrategiRequestDtoWrapper>? action = null)
        {
            CreateDistributionsstrategiRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateDistributionsstrategiInBeskedtypeV1Facade();
            action?.Invoke(input);
            CreateDistributionsstrategiRequestDto body = input.Build();

            await CreateDistributionsstrategi(body);
        }

        public class CreateDistributionsstrategiRequestDtoWrapper
        {
             public EntityTypeCodeList EntitetType { get; set; }
             public StrategyTypeCodeList Strategitype { get; set; }

             public CreateDistributionsstrategiRequestDto Build()
             {
                 return new CreateDistributionsstrategiRequestDto(EntitetType, Strategitype);
             }
        }

        public async Task DeleteDistributionsstrategi(DeleteDistributionsstrategiRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteDistributionsstrategiAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteDistributionsstrategi(Action<DeleteDistributionsstrategiRequestDtoWrapper>? action = null)
        {
            DeleteDistributionsstrategiRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteDistributionsstrategiInBeskedtypeV1Facade();
            action?.Invoke(input);
            DeleteDistributionsstrategiRequestDto body = input.Build();

            await DeleteDistributionsstrategi(body);
        }

        public class DeleteDistributionsstrategiRequestDtoWrapper
        {
             public EntityTypeCodeList EntitetType { get; set; }
             public StrategyTypeCodeList Strategitype { get; set; }

             public DeleteDistributionsstrategiRequestDto Build()
             {
                 return new DeleteDistributionsstrategiRequestDto(EntitetType, Strategitype);
             }
        }

        public async Task<GetBeskedtypeResponseDto> GetBeskedtyper()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBeskedtyperAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetDistributionsstrategiResponseDto> GetDistributionsstrategier()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetDistributionsstrategierAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetTilladtAbonnementResponseDto> GetTilladteAbonnementer()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTilladteAbonnementerAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateBeskedtype(EntityTypeCodeList entitetType, UpdateBeskedtypeRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateBeskedtypeAsync(entitetType, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateBeskedtype(EntityTypeCodeList entitetType, Action<UpdateBeskedtypeRequestDtoWrapper>? action = null)
        {
            UpdateBeskedtypeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateBeskedtypeInBeskedtypeV1Facade();
            action?.Invoke(input);
            UpdateBeskedtypeRequestDto body = input.Build();

            await UpdateBeskedtype(entitetType, body);
        }

        public class UpdateBeskedtypeRequestDtoWrapper
        {
             public string Navn { get; set; }
             public string Beskrivelse { get; set; }

             public UpdateBeskedtypeRequestDto Build()
             {
                 return new UpdateBeskedtypeRequestDto(Beskrivelse, Navn);
             }
        }

        protected override BeskedtypeClient GetServiceClient(HttpClient httpClient) => new BeskedtypeClient(httpClient);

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
