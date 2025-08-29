#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;
using Star.JobSearch.ClientApi.V2.Joboenske;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class JoboenskeV2Facade : ServiceFacadeBase<JoboenskeClient>
    {
        private readonly IJobSearchDefaultDataProvider _defaultDataProvider;
        private readonly IJobSearchEndpointProvider _endpointProvider;

        public JoboenskeV2Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IJobSearchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IJobSearchEndpointProvider>();
        }

        public async Task<Guid> CreateJoboenske(JoboenskeDtoBase body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateJoboenskeAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateJoboensker(JoboenskerDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateJoboenskerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateJoboensker(Action<JoboenskerDtoWrapper>? action = null)
        {
            JoboenskerDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJoboenskerInJoboenskeV2Facade();
            action?.Invoke(input);
            JoboenskerDto body = input.Build();

            await CreateJoboensker(body);
        }

        public class JoboenskerDtoWrapper
        {
             public ICollection<JoboenskeDto> Joboensker { get; set; }

             public JoboenskerDto Build()
             {
                 return new JoboenskerDto(Joboensker);
             }
        }

        public async Task DeleteJoboenske(Guid joboenskeIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJoboenskeAsync(civilRegistrationIdentifier, joboenskeIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<JoboenskerDto> GetJoboenske(Guid jobTargetIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJoboenskeAsync(civilRegistrationIdentifier, jobTargetIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<JoboenskehistorikResponseDto> Getjoboenskehistorik()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetjoboenskehistorikAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<JoboenskerDto> GetJoboensker()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJoboenskerAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateJoboenske(Guid joboenskeIdentifier, JoboenskeUpdateDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJoboenskeAsync(civilRegistrationIdentifier, joboenskeIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJoboenske(Guid joboenskeIdentifier, Action<JoboenskeUpdateDtoWrapper>? action = null)
        {
            JoboenskeUpdateDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJoboenskeInJoboenskeV2Facade();
            action?.Invoke(input);
            JoboenskeUpdateDto body = input.Build();

            await UpdateJoboenske(joboenskeIdentifier, body);
        }

        public class JoboenskeUpdateDtoWrapper
        {
             public Boolean HarUddannelse { get; set; }
             public int? AarSidstBrugt { get; set; }
             public int? MaanederMedErfaring { get; set; }

             public JoboenskeUpdateDto Build()
             {
                 return new JoboenskeUpdateDto(AarSidstBrugt, HarUddannelse, MaanederMedErfaring);
             }
        }

        protected override JoboenskeClient GetServiceClient(HttpClient httpClient) => new JoboenskeClient(httpClient);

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
