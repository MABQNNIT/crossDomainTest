#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.JobAd;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobAdV1Facade : ServiceFacadeBase<JobAdClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobAdV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<int> AddJobannonce(OpretJobannonceForespoergelseDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.AddJobannonceAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<int> AddJobannonce(Action<OpretJobannonceForespoergelseDtoWrapper>? action = null)
        {
            OpretJobannonceForespoergelseDtoWrapper input = _defaultDataProvider.GetDefaultDataForAddJobannonceInJobAdV1Facade();
            action?.Invoke(input);
            OpretJobannonceForespoergelseDto body = input.Build();

            return await AddJobannonce(body);
        }

        public class OpretJobannonceForespoergelseDtoWrapper
        {
             public JobannonceBaseDto Jobannonce { get; set; }

             public OpretJobannonceForespoergelseDto Build()
             {
                 return new OpretJobannonceForespoergelseDto(Jobannonce);
             }
        }

        public async Task CloseJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CloseJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task DeleteJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<HentJobannonceResultatDto> GetJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task<HentJobannonceHistorikResultatDto> GetJobannonceHistory(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobannonceHistoryAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task<long> GetTicket(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTicketAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task<Boolean> IsValidJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.IsValidJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata));
        }

        public async Task<int> PublishJobannonce(int jobannonceId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.PublishJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<int> SaveJobannonceAsDraft(int jobannonceId, GemJobannonceSomKladdeForespoergelseDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.SaveJobannonceAsDraftAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<int> SaveJobannonceAsDraft(int jobannonceId, Action<GemJobannonceSomKladdeForespoergelseDtoWrapper>? action = null)
        {
            GemJobannonceSomKladdeForespoergelseDtoWrapper input = _defaultDataProvider.GetDefaultDataForSaveJobannonceAsDraftInJobAdV1Facade();
            action?.Invoke(input);
            GemJobannonceSomKladdeForespoergelseDto body = input.Build();

            return await SaveJobannonceAsDraft(jobannonceId, body);
        }

        public class GemJobannonceSomKladdeForespoergelseDtoWrapper
        {
             public JobannonceBaseDto Jobannonce { get; set; }

             public GemJobannonceSomKladdeForespoergelseDto Build()
             {
                 return new GemJobannonceSomKladdeForespoergelseDto(Jobannonce);
             }
        }

        public async Task<SoegJobannonceResultatDto> SearchJobannonce(IEnumerable<int> jobcenterkoder, string jobcenterNavn, string kontaktIdentifikation, DateTime? opdateretTidspunktFra, DateTime? opdateretTidspunktTil, string cvrNummerEllerPNummer, int? jobannonceId, IEnumerable<JobannonceEgenskabTypeCodeList> jobannonceEgenskaber, int? kommuneNummer, IEnumerable<StillingsbetegnelseDto> stillingsBetegnelser, int? sidenummer, int? sideStoerelse, string oprettetAf, int? regionsnummer, JobannonceStatusTypeCodeList? status, string sagsbehandlerId, string soegeparametre)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SearchJobannonceAsync(jobcenterkoder, jobcenterNavn, kontaktIdentifikation, opdateretTidspunktFra, opdateretTidspunktTil, cvrNummerEllerPNummer, jobannonceId, jobannonceEgenskaber, kommuneNummer, stillingsBetegnelser, sidenummer, sideStoerelse, oprettetAf, regionsnummer, status, sagsbehandlerId, soegeparametre, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateJobannonce(int jobannonceId, OpdaterJobannonceForespoergelseDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobannonceAsync(jobannonceId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobannonce(int jobannonceId, Action<OpdaterJobannonceForespoergelseDtoWrapper>? action = null)
        {
            OpdaterJobannonceForespoergelseDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobannonceInJobAdV1Facade();
            action?.Invoke(input);
            OpdaterJobannonceForespoergelseDto body = input.Build();

            await UpdateJobannonce(jobannonceId, body);
        }

        public class OpdaterJobannonceForespoergelseDtoWrapper
        {
             public JobannonceBaseDto Jobannonce { get; set; }

             public OpdaterJobannonceForespoergelseDto Build()
             {
                 return new OpdaterJobannonceForespoergelseDto(Jobannonce);
             }
        }

        protected override JobAdClient GetServiceClient(HttpClient httpClient) => new JobAdClient(httpClient);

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
