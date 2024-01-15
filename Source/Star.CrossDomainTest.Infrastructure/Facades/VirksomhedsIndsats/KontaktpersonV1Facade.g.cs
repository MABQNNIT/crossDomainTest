#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.Kontaktperson;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class KontaktpersonV1Facade : ServiceFacadeBase<KontaktpersonClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public KontaktpersonV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task<CreateKontaktpersonResponseDto> CreateKontaktperson(Guid? id, CreateKontaktpersonRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateKontaktpersonAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateKontaktpersonResponseDto> CreateKontaktperson(Guid? id, Action<CreateKontaktpersonRequestDtoWrapper>? action = null)
        {
            CreateKontaktpersonRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateKontaktpersonInKontaktpersonV1Facade();
            action?.Invoke(input);
            CreateKontaktpersonRequestDto body = input.Build();

            return await CreateKontaktperson(id, body);
        }

        public class CreateKontaktpersonRequestDtoWrapper
        {
             public KontaktpersonDto Kontaktperson { get; set; }

             public CreateKontaktpersonRequestDto Build()
             {
                 return new CreateKontaktpersonRequestDto(Kontaktperson);
             }
        }

        public async Task DeleteKontaktperson(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteKontaktpersonAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetKontaktpersonResponseDto> GetKontaktperson(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetKontaktpersonAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<SoegKontaktpersonerResponseDto> SoegKontaktpersoner(string navn, string telefonnummer, string emailadresse, string cvrNummer, string pNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.SoegKontaktpersonerAsync(navn, telefonnummer, emailadresse, cvrNummer, pNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateKontaktperson(Guid id, UpdateKontaktpersonRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateKontaktpersonAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateKontaktperson(Guid id, Action<UpdateKontaktpersonRequestDtoWrapper>? action = null)
        {
            UpdateKontaktpersonRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateKontaktpersonInKontaktpersonV1Facade();
            action?.Invoke(input);
            UpdateKontaktpersonRequestDto body = input.Build();

            await UpdateKontaktperson(id, body);
        }

        public class UpdateKontaktpersonRequestDtoWrapper
        {
             public KontaktpersonDto Kontaktperson { get; set; }

             public UpdateKontaktpersonRequestDto Build()
             {
                 return new UpdateKontaktpersonRequestDto(Kontaktperson);
             }
        }

        protected override KontaktpersonClient GetServiceClient(HttpClient httpClient) => new KontaktpersonClient(httpClient);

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
