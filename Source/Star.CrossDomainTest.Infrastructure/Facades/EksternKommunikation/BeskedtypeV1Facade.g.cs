#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.EksternKommunikation.ClientApi.Shared;
using Star.EksternKommunikation.ClientApi.V1.Beskedtype;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BeskedtypeV1Facade : ServiceFacadeBase<BeskedtypeClient>
    {
        private readonly IEksternKommunikationDefaultDataProvider _defaultDataProvider;
        private readonly IEksternKommunikationEndpointProvider _endpointProvider;

        public BeskedtypeV1Facade(ITestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksternKommunikationDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksternKommunikationEndpointProvider>();
        }

        public async Task<int> CreateBeskedtype(CreateBeskedtypeRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateBeskedtypeAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<int> CreateBeskedtype(Action<CreateBeskedtypeRequestDtoWrapper>? action = null)
        {
            CreateBeskedtypeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateBeskedtypeInBeskedtypeV1Facade();
            action?.Invoke(input);
            CreateBeskedtypeRequestDto body = input.Build();

            return await CreateBeskedtype(body);
        }

        public class CreateBeskedtypeRequestDtoWrapper
        {
             public string Navn { get; set; }
             public string Beskrivelse { get; set; }
             public DateTime Startdato { get; set; }
             public DateTime? Slutdato { get; set; }
             public int BeskedtypeId { get; set; }

             public CreateBeskedtypeRequestDto Build()
             {
                 return new CreateBeskedtypeRequestDto(BeskedtypeId, Beskrivelse, Navn, Slutdato, Startdato);
             }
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
             public int BeskedtypeId { get; set; }
             public StrategyTypeCodeList Strategitype { get; set; }

             public CreateDistributionsstrategiRequestDto Build()
             {
                 return new CreateDistributionsstrategiRequestDto(BeskedtypeId, Strategitype);
             }
        }

        public async Task CreateTilladtAbonnement(CreateTilladtAbonnementRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateTilladtAbonnementAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateTilladtAbonnement(Action<CreateTilladtAbonnementRequestDtoWrapper>? action = null)
        {
            CreateTilladtAbonnementRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateTilladtAbonnementInBeskedtypeV1Facade();
            action?.Invoke(input);
            CreateTilladtAbonnementRequestDto body = input.Build();

            await CreateTilladtAbonnement(body);
        }

        public class CreateTilladtAbonnementRequestDtoWrapper
        {
             public int BeskedtypeId { get; set; }
             public OrganisationTypeCodeList OrganisationType { get; set; }

             public CreateTilladtAbonnementRequestDto Build()
             {
                 return new CreateTilladtAbonnementRequestDto(BeskedtypeId, OrganisationType);
             }
        }

        public async Task CreateTilladtSystemAbonnement(CreateTilladtSystemAbonnementRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateTilladtSystemAbonnementAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateTilladtSystemAbonnement(Action<CreateTilladtSystemAbonnementRequestDtoWrapper>? action = null)
        {
            CreateTilladtSystemAbonnementRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateTilladtSystemAbonnementInBeskedtypeV1Facade();
            action?.Invoke(input);
            CreateTilladtSystemAbonnementRequestDto body = input.Build();

            await CreateTilladtSystemAbonnement(body);
        }

        public class CreateTilladtSystemAbonnementRequestDtoWrapper
        {
             public int BeskedtypeId { get; set; }
             public OrganisationTypeCodeList OrganisationType { get; set; }
             public string OrganisationKode { get; set; }
             public Guid SystemIdentifier { get; set; }

             public CreateTilladtSystemAbonnementRequestDto Build()
             {
                 return new CreateTilladtSystemAbonnementRequestDto(BeskedtypeId, OrganisationKode, OrganisationType, SystemIdentifier);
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
             public int BeskedtypeId { get; set; }
             public StrategyTypeCodeList Strategitype { get; set; }

             public DeleteDistributionsstrategiRequestDto Build()
             {
                 return new DeleteDistributionsstrategiRequestDto(BeskedtypeId, Strategitype);
             }
        }

        public async Task DeleteTilladtAbonnement(DeleteTilladtAbonnementRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteTilladtAbonnementAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteTilladtAbonnement(Action<DeleteTilladtAbonnementRequestDtoWrapper>? action = null)
        {
            DeleteTilladtAbonnementRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteTilladtAbonnementInBeskedtypeV1Facade();
            action?.Invoke(input);
            DeleteTilladtAbonnementRequestDto body = input.Build();

            await DeleteTilladtAbonnement(body);
        }

        public class DeleteTilladtAbonnementRequestDtoWrapper
        {
             public int BeskedtypeId { get; set; }
             public OrganisationTypeCodeList OrganisationType { get; set; }

             public DeleteTilladtAbonnementRequestDto Build()
             {
                 return new DeleteTilladtAbonnementRequestDto(BeskedtypeId, OrganisationType);
             }
        }

        public async Task DeleteTilladtSystemAbonnement(DeleteTilladtSystemAbonnementRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteTilladtSystemAbonnementAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task DeleteTilladtSystemAbonnement(Action<DeleteTilladtSystemAbonnementRequestDtoWrapper>? action = null)
        {
            DeleteTilladtSystemAbonnementRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForDeleteTilladtSystemAbonnementInBeskedtypeV1Facade();
            action?.Invoke(input);
            DeleteTilladtSystemAbonnementRequestDto body = input.Build();

            await DeleteTilladtSystemAbonnement(body);
        }

        public class DeleteTilladtSystemAbonnementRequestDtoWrapper
        {
             public int BeskedtypeId { get; set; }
             public OrganisationTypeCodeList OrganisationType { get; set; }
             public string OrganisationKode { get; set; }
             public Guid SystemIdentifier { get; set; }

             public DeleteTilladtSystemAbonnementRequestDto Build()
             {
                 return new DeleteTilladtSystemAbonnementRequestDto(BeskedtypeId, OrganisationKode, OrganisationType, SystemIdentifier);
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

        public async Task<GetTilladtSystemAbonnementResponseDto> GetTilladteSystemAbonnementer()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTilladteSystemAbonnementerAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateBeskedtype(int beskedtypeId, UpdateBeskedtypeRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateBeskedtypeAsync(beskedtypeId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateBeskedtype(int beskedtypeId, Action<UpdateBeskedtypeRequestDtoWrapper>? action = null)
        {
            UpdateBeskedtypeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateBeskedtypeInBeskedtypeV1Facade();
            action?.Invoke(input);
            UpdateBeskedtypeRequestDto body = input.Build();

            await UpdateBeskedtype(beskedtypeId, body);
        }

        public class UpdateBeskedtypeRequestDtoWrapper
        {
             public string Navn { get; set; }
             public string Beskrivelse { get; set; }
             public DateTime Startdato { get; set; }
             public DateTime? Slutdato { get; set; }

             public UpdateBeskedtypeRequestDto Build()
             {
                 return new UpdateBeskedtypeRequestDto(Beskrivelse, Navn, Slutdato, Startdato);
             }
        }

        protected override BeskedtypeClient GetServiceClient(HttpClient httpClient) => new BeskedtypeClient(httpClient);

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
