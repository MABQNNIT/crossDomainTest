#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksterneData.ClientApi.Shared;
using Star.EksterneData.ClientApi.V1.Jobcenter;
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
    public partial class JobcenterV1Facade : ServiceFacadeBase<JobcenterClient>
    {
        private readonly IEksterneDataDefaultDataProvider _defaultDataProvider;
        private readonly IEksterneDataEndpointProvider _endpointProvider;

        public JobcenterV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksterneDataDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksterneDataEndpointProvider>();
        }

        public async Task<int> CreateSubJobcenter(int jobcenterKode, CreateSubJobcenterRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateSubJobcenterAsync(jobcenterKode, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<int> CreateSubJobcenter(int jobcenterKode, Action<CreateSubJobcenterRequestDtoWrapper>? action = null)
        {
            CreateSubJobcenterRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateSubJobcenterInJobcenterV1Facade();
            action?.Invoke(input);
            CreateSubJobcenterRequestDto body = input.Build();

            return await CreateSubJobcenter(jobcenterKode, body);
        }

        public class CreateSubJobcenterRequestDtoWrapper
        {
             public string JobcenterNavn { get; set; }
             public string Telefonnummer { get; set; }
             public string Faxnummer { get; set; }
             public string Hjemmeside { get; set; }
             public JobcenterAdresseDto AdresseStruktur { get; set; }
             public ICollection<JobcenterAabningstiderDto> JobcenterAabningstider { get; set; }
             public ICollection<JobcenterTelefontiderDto> JobcenterTelefontiderSamling { get; set; }
             public string JobcenterIntroduktionstekst { get; set; }

             public CreateSubJobcenterRequestDto Build()
             {
                 return new CreateSubJobcenterRequestDto(AdresseStruktur, Faxnummer, Hjemmeside, JobcenterAabningstider, JobcenterIntroduktionstekst, JobcenterNavn, JobcenterTelefontiderSamling, Telefonnummer);
             }
        }

        public async Task DeleteSubJobcenter(int jobcenterKode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteSubJobcenterAsync(jobcenterKode, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetJobcenterCodeListResponseDto> GetJobcenterCodeList()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobcenterCodeListAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobcenterListeResponseDto> GetJobcenterListe()
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobcenterListeAsync(activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobcenterOplysningerResponseDto> GetJobcenterOplysninger(int jobcenterKode)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobcenterOplysningerAsync(jobcenterKode, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateJobcenterOplysninger(int jobcenterKode, UpdateJobcenterOplysningerRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobcenterOplysningerAsync(jobcenterKode, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobcenterOplysninger(int jobcenterKode, Action<UpdateJobcenterOplysningerRequestDtoWrapper>? action = null)
        {
            UpdateJobcenterOplysningerRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobcenterOplysningerInJobcenterV1Facade();
            action?.Invoke(input);
            UpdateJobcenterOplysningerRequestDto body = input.Build();

            await UpdateJobcenterOplysninger(jobcenterKode, body);
        }

        public class UpdateJobcenterOplysningerRequestDtoWrapper
        {
             public string JobcenterNavn { get; set; }
             public string Telefonnummer { get; set; }
             public string Faxnummer { get; set; }
             public string Hjemmeside { get; set; }
             public JobcenterAdresseDto AdresseStruktur { get; set; }
             public ICollection<JobcenterAabningstiderDto> JobcenterAabningstider { get; set; }
             public ICollection<JobcenterTelefontiderDto> JobcenterTelefontiderSamling { get; set; }
             public string JobcenterIntroduktionstekst { get; set; }

             public UpdateJobcenterOplysningerRequestDto Build()
             {
                 return new UpdateJobcenterOplysningerRequestDto(AdresseStruktur, Faxnummer, Hjemmeside, JobcenterAabningstider, JobcenterIntroduktionstekst, JobcenterNavn, JobcenterTelefontiderSamling, Telefonnummer);
             }
        }

        public async Task UpdateVirksomhedscenter(int jobcenterKode, UpdateVirksomhedscenterRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateVirksomhedscenterAsync(jobcenterKode, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateVirksomhedscenter(int jobcenterKode, Action<UpdateVirksomhedscenterRequestDtoWrapper>? action = null)
        {
            UpdateVirksomhedscenterRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateVirksomhedscenterInJobcenterV1Facade();
            action?.Invoke(input);
            UpdateVirksomhedscenterRequestDto body = input.Build();

            await UpdateVirksomhedscenter(jobcenterKode, body);
        }

        public class UpdateVirksomhedscenterRequestDtoWrapper
        {
             public Boolean ErVirksomhedscenter { get; set; }

             public UpdateVirksomhedscenterRequestDto Build()
             {
                 return new UpdateVirksomhedscenterRequestDto(ErVirksomhedscenter);
             }
        }

        protected override JobcenterClient GetServiceClient(HttpClient httpClient) => new JobcenterClient(httpClient);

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
