#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.VirksomhedsIndsats.ClientApi.Shared;
using Star.VirksomhedsIndsats.ClientApi.V1.CvArchive;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.VirksomhedsIndsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class CvArchiveV1Facade : ServiceFacadeBase<CvArchiveClient>
    {
        private readonly IVirksomhedsIndsatsDefaultDataProvider _defaultDataProvider;
        private readonly IVirksomhedsIndsatsEndpointProvider _endpointProvider;

        public CvArchiveV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVirksomhedsIndsatsEndpointProvider>();
        }

        public async Task AddCvs(Guid id, AddCvsRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.AddCvsAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task AddCvs(Guid id, Action<AddCvsRequestDtoWrapper>? action = null)
        {
            AddCvsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForAddCvsInCvArchiveV1Facade();
            action?.Invoke(input);
            AddCvsRequestDto body = input.Build();

            await AddCvs(id, body);
        }

        public class AddCvsRequestDtoWrapper
        {
             public ICollection<CvDto> Cvs { get; set; }

             public AddCvsRequestDto Build()
             {
                 return new AddCvsRequestDto(Cvs);
             }
        }

        public async Task<CreateCvArchiveResponseDto> CreateCvArchive(CreateCvArchiveRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateCvArchiveAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<CreateCvArchiveResponseDto> CreateCvArchive(Action<CreateCvArchiveRequestDtoWrapper>? action = null)
        {
            CreateCvArchiveRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateCvArchiveInCvArchiveV1Facade();
            action?.Invoke(input);
            CreateCvArchiveRequestDto body = input.Build();

            return await CreateCvArchive(body);
        }

        public class CreateCvArchiveRequestDtoWrapper
        {
             public CvArchiveSetDto CvArchive { get; set; }
             public Guid? Id { get; set; }

             public CreateCvArchiveRequestDto Build()
             {
                 return new CreateCvArchiveRequestDto(CvArchive, Id);
             }
        }

        public async Task DeleteCvArchive(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteCvArchiveAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetCvArchiveResponseDto> GetCvArchive(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvArchiveAsync(id, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetCvArchivesResponseDto> GetCvArchives(Guid contactPersonExternalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetCvArchivesAsync(contactPersonExternalIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task RemoveCvs(Guid id, RemoveCvsRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.RemoveCvsAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task RemoveCvs(Guid id, Action<RemoveCvsRequestDtoWrapper>? action = null)
        {
            RemoveCvsRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForRemoveCvsInCvArchiveV1Facade();
            action?.Invoke(input);
            RemoveCvsRequestDto body = input.Build();

            await RemoveCvs(id, body);
        }

        public class RemoveCvsRequestDtoWrapper
        {
             public ICollection<CvDto> Cvs { get; set; }

             public RemoveCvsRequestDto Build()
             {
                 return new RemoveCvsRequestDto(Cvs);
             }
        }

        public async Task UpdateCvArchive(Guid id, UpdateCvArchiveRequestDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateCvArchiveAsync(id, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateCvArchive(Guid id, Action<UpdateCvArchiveRequestDtoWrapper>? action = null)
        {
            UpdateCvArchiveRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateCvArchiveInCvArchiveV1Facade();
            action?.Invoke(input);
            UpdateCvArchiveRequestDto body = input.Build();

            await UpdateCvArchive(id, body);
        }

        public class UpdateCvArchiveRequestDtoWrapper
        {
             public CvArchiveSetDto CvArchive { get; set; }

             public UpdateCvArchiveRequestDto Build()
             {
                 return new UpdateCvArchiveRequestDto(CvArchive);
             }
        }

        public async Task UpdateLastUsedDateTime(Guid id)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateLastUsedDateTimeAsync(id, activeOrganisation, requestUserMetadata, requestId));
        }

        protected override CvArchiveClient GetServiceClient(HttpClient httpClient) => new CvArchiveClient(httpClient);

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
