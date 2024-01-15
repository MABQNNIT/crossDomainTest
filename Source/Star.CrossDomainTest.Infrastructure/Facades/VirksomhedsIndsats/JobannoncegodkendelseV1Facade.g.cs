#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.Jobannoncegodkendelse;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobannoncegodkendelseV1Facade : ServiceFacadeBase<JobannoncegodkendelseClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobannoncegodkendelseV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task FrigoerLaasteJobannoncer(FrigoerLaasteJobannoncerRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.FrigoerLaasteJobannoncerAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task FrigoerLaasteJobannoncer(Action<FrigoerLaasteJobannoncerRequestDtoWrapper>? action = null)
        {
            FrigoerLaasteJobannoncerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForFrigoerLaasteJobannoncerInJobannoncegodkendelseV1Facade();
            action?.Invoke(input);
            FrigoerLaasteJobannoncerRequestDto body = input.Build();

            await FrigoerLaasteJobannoncer(body);
        }

        public class FrigoerLaasteJobannoncerRequestDtoWrapper
        {
             public Guid Sagsbehandler { get; set; }

             public FrigoerLaasteJobannoncerRequestDto Build()
             {
                 return new FrigoerLaasteJobannoncerRequestDto(Sagsbehandler);
             }
        }

        public async Task<GetAfventerGodkendelseAntalResponseDto> GetAfventerGodkendelseAntal()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAfventerGodkendelseAntalAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAkkumuleretStatistikResponseDto> GetAkkumuleretStatistik(GetAkkumuleretStatistikRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAkkumuleretStatistikAsync(activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetAkkumuleretStatistikResponseDto> GetAkkumuleretStatistik(Action<GetAkkumuleretStatistikRequestDtoWrapper>? action = null)
        {
            GetAkkumuleretStatistikRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetAkkumuleretStatistikInJobannoncegodkendelseV1Facade();
            action?.Invoke(input);
            GetAkkumuleretStatistikRequestDto body = input.Build();

            return await GetAkkumuleretStatistik(body);
        }

        public class GetAkkumuleretStatistikRequestDtoWrapper
        {
             public int DageSiden { get; set; }

             public GetAkkumuleretStatistikRequestDto Build()
             {
                 return new GetAkkumuleretStatistikRequestDto(DageSiden);
             }
        }

        public async Task<GetIndividuelStatitiskResponseDto> GetIndividuelStatitisk(Guid sagsbehandler, int dageSiden)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetIndividuelStatitiskAsync(sagsbehandler, dageSiden, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobannonceDuplikaterResponseDto> GetJobannonceDuplikater(Guid jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobannonceDuplikaterAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobannoncegodkendelseResponseDto> GetJobannonceGodkendelse(Guid jobannonceId, GetJobannoncegodkendelseRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobannonceGodkendelseAsync(jobannonceId, activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetJobannoncegodkendelseResponseDto> GetJobannonceGodkendelse(Guid jobannonceId, Action<GetJobannoncegodkendelseRequestDtoWrapper>? action = null)
        {
            GetJobannoncegodkendelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetJobannonceGodkendelseInJobannoncegodkendelseV1Facade();
            action?.Invoke(input);
            GetJobannoncegodkendelseRequestDto body = input.Build();

            return await GetJobannonceGodkendelse(jobannonceId, body);
        }

        public class GetJobannoncegodkendelseRequestDtoWrapper
        {
             public Guid Sagsbehandler { get; set; }
             public Boolean BliverRedigeret { get; set; }
             public Boolean TagLaas { get; set; }

             public GetJobannoncegodkendelseRequestDto Build()
             {
                 return new GetJobannoncegodkendelseRequestDto(BliverRedigeret, Sagsbehandler, TagLaas);
             }
        }

        public async Task<GetNaesteJobannoncegodkendelseResponseDto> GetNaesteJobannonceGodkendelse(GetNaesteJobannoncegodkendelseRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetNaesteJobannonceGodkendelseAsync(activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetNaesteJobannoncegodkendelseResponseDto> GetNaesteJobannonceGodkendelse(Action<GetNaesteJobannoncegodkendelseRequestDtoWrapper>? action = null)
        {
            GetNaesteJobannoncegodkendelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetNaesteJobannonceGodkendelseInJobannoncegodkendelseV1Facade();
            action?.Invoke(input);
            GetNaesteJobannoncegodkendelseRequestDto body = input.Build();

            return await GetNaesteJobannonceGodkendelse(body);
        }

        public class GetNaesteJobannoncegodkendelseRequestDtoWrapper
        {
             public Guid Sagsbehandler { get; set; }
             public Boolean TagLaas { get; set; }

             public GetNaesteJobannoncegodkendelseRequestDto Build()
             {
                 return new GetNaesteJobannoncegodkendelseRequestDto(Sagsbehandler, TagLaas);
             }
        }

        public async Task<GetSagsbehandlerStatistikResponseDto> GetSagsbehandlerStatistik(GetSagsbehandlerStatistikRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSagsbehandlerStatistikAsync(activeOrganisation, requestUserMetadata, body));
        }

        public async Task<GetSagsbehandlerStatistikResponseDto> GetSagsbehandlerStatistik(Action<GetSagsbehandlerStatistikRequestDtoWrapper>? action = null)
        {
            GetSagsbehandlerStatistikRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGetSagsbehandlerStatistikInJobannoncegodkendelseV1Facade();
            action?.Invoke(input);
            GetSagsbehandlerStatistikRequestDto body = input.Build();

            return await GetSagsbehandlerStatistik(body);
        }

        public class GetSagsbehandlerStatistikRequestDtoWrapper
        {
             public int DageSiden { get; set; }

             public GetSagsbehandlerStatistikRequestDto Build()
             {
                 return new GetSagsbehandlerStatistikRequestDto(DageSiden);
             }
        }

        public async Task<GetTidligereJobannonceTekstResponseDto> GetTidligereJobannonceTekst(Guid jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTidligereJobannonceTekstAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task GodkendJobannonce(Guid jobannonceId, GodkendJobannonceRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.GodkendJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task GodkendJobannonce(Guid jobannonceId, Action<GodkendJobannonceRequestDtoWrapper>? action = null)
        {
            GodkendJobannonceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForGodkendJobannonceInJobannoncegodkendelseV1Facade();
            action?.Invoke(input);
            GodkendJobannonceRequestDto body = input.Build();

            await GodkendJobannonce(jobannonceId, body);
        }

        public class GodkendJobannonceRequestDtoWrapper
        {
             public Guid Sagsbehandler { get; set; }

             public GodkendJobannonceRequestDto Build()
             {
                 return new GodkendJobannonceRequestDto(Sagsbehandler);
             }
        }

        public async Task ParkerJobannonce(Guid jobannonceId, ParkerJobannonceRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ParkerJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task ParkerJobannonce(Guid jobannonceId, Action<ParkerJobannonceRequestDtoWrapper>? action = null)
        {
            ParkerJobannonceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForParkerJobannonceInJobannoncegodkendelseV1Facade();
            action?.Invoke(input);
            ParkerJobannonceRequestDto body = input.Build();

            await ParkerJobannonce(jobannonceId, body);
        }

        public class ParkerJobannonceRequestDtoWrapper
        {
             public JobannoncegodkendelseDto Jobannoncegodkendelse { get; set; }
             public Guid Sagsbehandler { get; set; }
             public int ParkeretMinutter { get; set; }
             public string Kommentar { get; set; }

             public ParkerJobannonceRequestDto Build()
             {
                 return new ParkerJobannonceRequestDto(Jobannoncegodkendelse, Kommentar, ParkeretMinutter, Sagsbehandler);
             }
        }

        public async Task ProcesserJobannonce(Guid jobannonceId, ProcesserJobannonceRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.ProcesserJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task ProcesserJobannonce(Guid jobannonceId, Action<ProcesserJobannonceRequestDtoWrapper>? action = null)
        {
            ProcesserJobannonceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForProcesserJobannonceInJobannoncegodkendelseV1Facade();
            action?.Invoke(input);
            ProcesserJobannonceRequestDto body = input.Build();

            await ProcesserJobannonce(jobannonceId, body);
        }

        public class ProcesserJobannonceRequestDtoWrapper
        {
             public JobannoncegodkendelseDto Jobannoncegodkendelse { get; set; }
             public Guid Sagsbehandler { get; set; }
             public string Kommentar { get; set; }
             public string EmailBroedtekst { get; set; }
             public Boolean Straksgodkend { get; set; }

             public ProcesserJobannonceRequestDto Build()
             {
                 return new ProcesserJobannonceRequestDto(EmailBroedtekst, Jobannoncegodkendelse, Kommentar, Sagsbehandler, Straksgodkend);
             }
        }

        protected override JobannoncegodkendelseClient GetServiceClient(HttpClient httpClient) => new JobannoncegodkendelseClient(httpClient);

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
