#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Match.CodeLists;
using Star.Match.CodeLists;
using Star.Match.CodeLists;
using Star.EksterneData.CodeLists;
using Star.EksterneData.CodeLists;
using Star.Match.CodeLists;
using Star.Match.ClientApi.V1.PersonJobAgent;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Match
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class PersonJobAgentV1Facade : ServiceFacadeBase<PersonJobAgentClient>
    {
        private readonly IMatchDefaultDataProvider _defaultDataProvider;
        private readonly IMatchEndpointProvider _endpointProvider;

        public PersonJobAgentV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IMatchDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IMatchEndpointProvider>();
        }

        public async Task CreateJobAgent(CreateJobAgentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateJobAgentAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateJobAgent(Action<CreateJobAgentRequestDtoWrapper>? action = null)
        {
            CreateJobAgentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateJobAgentInPersonJobAgentV1Facade();
            action?.Invoke(input);
            CreateJobAgentRequestDto body = input.Build();

            await CreateJobAgent(body);
        }

        public class CreateJobAgentRequestDtoWrapper
        {
             public string Title { get; set; }
             public Boolean IsLinkedToWidk { get; set; }
             public JobAgentDto JobAgent { get; set; }
             public SearchParametersDto SearchParameters { get; set; }

             public CreateJobAgentRequestDto Build()
             {
                 return new CreateJobAgentRequestDto(JobAgent, SearchParameters, Title, IsLinkedToWidk);
             }
        }

        public async Task DeleteJobAgent(Guid jobagentIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteJobAgentAsync(jobagentIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetJobAgentByIdentifierDto> GetJobAgent(Guid jobagentIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAgentAsync(jobagentIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<string> GetJobAgentRelayUrl(Guid jobAgentRelayUrlIdentifier)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAgentRelayUrlAsync(jobAgentRelayUrlIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAgentsDto> GetJobAgents()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAgentsAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobAgentsDto> GetJobAgentsByEmail(string email)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobAgentsByEmailAsync(email, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateJobAgent(Guid jobagentIdentifier, UpdateJobAgentRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateJobAgentAsync(civilRegistrationIdentifier, jobagentIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateJobAgent(Guid jobagentIdentifier, Action<UpdateJobAgentRequestDtoWrapper>? action = null)
        {
            UpdateJobAgentRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateJobAgentInPersonJobAgentV1Facade();
            action?.Invoke(input);
            UpdateJobAgentRequestDto body = input.Build();

            await UpdateJobAgent(jobagentIdentifier, body);
        }

        public class UpdateJobAgentRequestDtoWrapper
        {
             public string Title { get; set; }
             public Boolean IsLinkedToWidk { get; set; }
             public JobAgentDto JobAgent { get; set; }
             public SearchParametersDto SearchParameters { get; set; }

             public UpdateJobAgentRequestDto Build()
             {
                 return new UpdateJobAgentRequestDto(JobAgent, SearchParameters, Title, IsLinkedToWidk);
             }
        }

        protected override PersonJobAgentClient GetServiceClient(HttpClient httpClient) => new PersonJobAgentClient(httpClient);

        protected override string GetEndpoint() => _endpointProvider.GetEndpoint();

        private static ActiveOrganisationDto CreateActiveOrganisation(ISecurityContext securityContext)
        {
            return new ActiveOrganisationDto(securityContext.Actor.Authority.OrganisationCode, securityContext.Actor.Authority.OrganisationType);
        }

        private static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            RequestOrganisationStructureDto requestOrganisationStructure = new RequestOrganisationStructureDto(securityContext.GetOriginalActor().Authority.OrganisationCode, securityContext.GetOriginalActor().Authority.OrganisationType);
            RequestUserStructureDto requestUserStructure = new RequestUserStructureDto(securityContext.Actor.Caller.CallerType, securityContext.Actor.Caller.Email, securityContext.Actor.Caller.Identifier, securityContext.Actor.Caller.FullName);
            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructure, requestUserStructure);
        }
    }
}
#pragma warning restore CS8618 //Non-nullable property
