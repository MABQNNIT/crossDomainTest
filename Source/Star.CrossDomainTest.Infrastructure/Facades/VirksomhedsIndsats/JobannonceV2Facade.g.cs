#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V2.Jobannonce;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobannonceV2Facade : ServiceFacadeBase<JobannonceClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public JobannonceV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<GetBilletResponseDto> CreateBillet(CreateBilletRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateBilletAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<GetBilletResponseDto> CreateBillet(Action<CreateBilletRequestDtoWrapper>? action = null)
        {
            CreateBilletRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateBilletInJobannonceV2Facade();
            action?.Invoke(input);
            CreateBilletRequestDto body = input.Build();

            return await CreateBillet(body);
        }

        public class CreateBilletRequestDtoWrapper
        {
             public Guid JobannonceId { get; set; }

             public CreateBilletRequestDto Build()
             {
                 return new CreateBilletRequestDto(JobannonceId);
             }
        }

        public async Task<CreateJobannonceResponseDto> CreateJobannonce(CreateJobannonceRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJobannonceAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateJobannonceResponseDto> CreateJobannonce(Action<CreateJobannonceRequestDtoWrapper>? action = null)
        {
            CreateJobannonceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobannonceInJobannonceV2Facade();
            action?.Invoke(input);
            CreateJobannonceRequestDto body = input.Build();

            return await CreateJobannonce(body);
        }

        public class CreateJobannonceRequestDtoWrapper
        {
             public JobannonceSetDto Jobannonce { get; set; }

             public CreateJobannonceRequestDto Build()
             {
                 return new CreateJobannonceRequestDto(Jobannonce);
             }
        }

        public async Task DeleteJobannonce(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJobannonceAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetBilletResponseDto> GetBillet(Guid billetId)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetBilletAsync(billetId, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetHistorikResponseDto> GetHistorik(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetHistorikAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobannonceResponseDto> GetJobannonce(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobannonceAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetLogoResponseDto> GetLogo(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetLogoAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetVisningerResponseDto> GetVisninger(DateTime fraTidspunkt, string cvrNummer, string pNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetVisningerAsync(fraTidspunkt, cvrNummer, pNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task InkrementerVisninger(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.InkrementerVisningerAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task LukJobannonce(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.LukJobannonceAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<SoegJobannoncerResponseDto> SoegJobannoncer(IEnumerable<int> ansvarligeJobcentrekoder, Guid? opretterEksternReference, Guid? kontaktpersonEksternReference, string cvrNummer, string pNummer, string arbejdsgiverNavn, int? kommunenummer, int? regionsnummer, IEnumerable<string> conceptUriDas, GodkendelsesstatusTypeCodeList? godkendelsesstatus, IEnumerable<JobannonceEgenskabSoegeTypeCodeList> jobannonceEgenskaber, DateTime? publiceringstidspunktFra, DateTime? publiceringstidspunktTil, DateTime? afpubliceringstidspunktFra, DateTime? afpubliceringstidspunktTil, DateTime? opdateretTidspunktFra, DateTime? opdateretTidspunktTil, int? sidenummer, int? sidestoerrelse)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SoegJobannoncerAsync(ansvarligeJobcentrekoder, opretterEksternReference, kontaktpersonEksternReference, cvrNummer, pNummer, arbejdsgiverNavn, kommunenummer, regionsnummer, conceptUriDas, godkendelsesstatus, jobannonceEgenskaber, publiceringstidspunktFra, publiceringstidspunktTil, afpubliceringstidspunktFra, afpubliceringstidspunktTil, opdateretTidspunktFra, opdateretTidspunktTil, sidenummer, sidestoerrelse, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateJobannonce(Guid id, UpdateJobannonceRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobannonceAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobannonce(Guid id, Action<UpdateJobannonceRequestDtoWrapper>? action = null)
        {
            UpdateJobannonceRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobannonceInJobannonceV2Facade();
            action?.Invoke(input);
            UpdateJobannonceRequestDto body = input.Build();

            await UpdateJobannonce(id, body);
        }

        public class UpdateJobannonceRequestDtoWrapper
        {
             public JobannonceSetDto Jobannonce { get; set; }

             public UpdateJobannonceRequestDto Build()
             {
                 return new UpdateJobannonceRequestDto(Jobannonce);
             }
        }

        protected override JobannonceClient GetServiceClient(HttpClient httpClient) => new JobannonceClient(httpClient);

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
