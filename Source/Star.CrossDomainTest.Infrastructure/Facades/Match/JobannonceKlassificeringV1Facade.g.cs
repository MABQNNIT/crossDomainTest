#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Match.ClientApi.Shared;
using Star.Match.ClientApi.V1.JobannonceKlassificering;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JobannonceKlassificeringV1Facade : ServiceFacadeBase<JobannonceKlassificeringClient>
    {
        private readonly IMatchDefaultDataProvider _defaultDataProvider;
        private readonly IMatchEndpointProvider _endpointProvider;

        public JobannonceKlassificeringV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IMatchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IMatchEndpointProvider>();
        }

        public async Task CreateJobAdClassification(JobAdClassificationDto body)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateJobAdClassificationAsync(activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateJobAdClassification(Action<JobAdClassificationDtoWrapper>? action = null)
        {
            JobAdClassificationDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobAdClassificationInJobannonceKlassificeringV1Facade();
            action?.Invoke(input);
            JobAdClassificationDto body = input.Build();

            await CreateJobAdClassification(body);
        }

        public class JobAdClassificationDtoWrapper
        {
             public string JobAdExternalIdentifier { get; set; }
             public JobannonceKlassificeringTypeCodeList ClassificationType { get; set; }

             public JobAdClassificationDto Build()
             {
                 return new JobAdClassificationDto(ClassificationType, JobAdExternalIdentifier);
             }
        }

        public async Task DeleteJobAdClassification(string jobAdExternalIdentifier, int? classificationType)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJobAdClassificationAsync(jobAdExternalIdentifier, classificationType, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<JobAdClassificationResponseDto> GetJobAdClassification(string jobAdExternalIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAdClassificationAsync(jobAdExternalIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override JobannonceKlassificeringClient GetServiceClient(HttpClient httpClient) => new JobannonceKlassificeringClient(httpClient);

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
