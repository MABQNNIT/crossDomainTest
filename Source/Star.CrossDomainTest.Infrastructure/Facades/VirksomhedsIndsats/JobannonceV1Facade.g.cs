#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.Jobannonce;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobannonceV1Facade : ServiceFacadeBase<JobannonceClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobannonceV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task CloseJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CloseJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<CreateJobannonceResponseDto> CreateJobannonce(CreateOrUpdateJobannonceRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJobannonceAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateJobannonceResponseDto> CreateJobannonce(Action<CreateOrUpdateJobannonceRequestDtoWrapper>? action = null)
        {
            CreateOrUpdateJobannonceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobannonceInJobannonceV1Facade();
            action?.Invoke(input);
            CreateOrUpdateJobannonceRequestDto body = input.Build();

            return await CreateJobannonce(body);
        }

        public class CreateOrUpdateJobannonceRequestDtoWrapper
        {
             public CreateOrUpdateJobannonceDto Jobannonce { get; set; }

             public CreateOrUpdateJobannonceRequestDto Build()
             {
                 return new CreateOrUpdateJobannonceRequestDto(Jobannonce);
             }
        }

        public async Task DeleteJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetJobannonceResponseDto> GetJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobannonceHistorikResponseDto> GetJobannonceHistorik(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobannonceHistorikAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetTicketResponseDto> GetTicket(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTicketAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task<IsValidJobannonceResponseDto> IsValidJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.IsValidJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task<PublishJobannonceResponseDto> PublishJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.PublishJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<SaveJobannonceAsDraftResponseDto> SaveJobannonceAsDraft(int? jobannonceId, SaveJobannonceAsDraftRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.SaveJobannonceAsDraftAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<SaveJobannonceAsDraftResponseDto> SaveJobannonceAsDraft(int? jobannonceId, Action<SaveJobannonceAsDraftRequestDtoWrapper>? action = null)
        {
            SaveJobannonceAsDraftRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForSaveJobannonceAsDraftInJobannonceV1Facade();
            action?.Invoke(input);
            SaveJobannonceAsDraftRequestDto body = input.Build();

            return await SaveJobannonceAsDraft(jobannonceId, body);
        }

        public class SaveJobannonceAsDraftRequestDtoWrapper
        {
             public DraftJobannonceDto Jobannonce { get; set; }

             public SaveJobannonceAsDraftRequestDto Build()
             {
                 return new SaveJobannonceAsDraftRequestDto(Jobannonce);
             }
        }

        public async Task<SearchJobannonceResponseDto> SearchJobannonce(IEnumerable<int> jobcenterkoder, string jobcenterNavn, string kontaktIdentifikation, DateTime? opdateretTidspunktFra, DateTime? opdateretTidspunktTil, string cvrNummerEllerPNummer, string virksomhedNavn, int? jobannonceId, IEnumerable<JobannonceEgenskabSoegeTypeCodeList> jobannonceEgenskaber, int? kommunenummer, IEnumerable<string> conceptUriDaKoder, string stillingsbetegnelseNavn, int? sidenummer, int? sideStoerrelse, string oprettetAf, int? regionsnummer, JobannonceStatusTypeCodeList? status, string sagsbehandlerRid)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchJobannonceAsync(jobcenterkoder, jobcenterNavn, kontaktIdentifikation, opdateretTidspunktFra, opdateretTidspunktTil, cvrNummerEllerPNummer, virksomhedNavn, jobannonceId, jobannonceEgenskaber, kommunenummer, conceptUriDaKoder, stillingsbetegnelseNavn, sidenummer, sideStoerrelse, oprettetAf, regionsnummer, status, sagsbehandlerRid, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateJobannonce(int jobannonceId, UpdateJobannonceRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobannonce(int jobannonceId, Action<UpdateJobannonceRequestDtoWrapper>? action = null)
        {
            UpdateJobannonceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobannonceInJobannonceV1Facade();
            action?.Invoke(input);
            UpdateJobannonceRequestDto body = input.Build();

            await UpdateJobannonce(jobannonceId, body);
        }

        public class UpdateJobannonceRequestDtoWrapper
        {
             public CreateOrUpdateJobannonceDto Jobannonce { get; set; }

             public UpdateJobannonceRequestDto Build()
             {
                 return new UpdateJobannonceRequestDto(Jobannonce);
             }
        }

        protected override JobannonceClient GetServiceClient(HttpClient httpClient) => new JobannonceClient(httpClient);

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
