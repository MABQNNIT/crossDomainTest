#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Asylovergivelse;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AsylovergivelseV1Facade : ServiceFacadeBase<AsylovergivelseClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public AsylovergivelseV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task CreateAsylovergivelse(CreateAsylovergivelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateAsylovergivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateAsylovergivelse(Action<CreateAsylovergivelseRequestDtoWrapper>? action = null)
        {
            CreateAsylovergivelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAsylovergivelseInAsylovergivelseV1Facade();
            action?.Invoke(input);
            CreateAsylovergivelseRequestDto body = input.Build();

            await CreateAsylovergivelse(body);
        }

        public class CreateAsylovergivelseRequestDtoWrapper
        {
             public DateTime Overgivelsesdato { get; set; }
             public DateTime? TidligCvOvergivelsesdato { get; set; }
             public DateTime? TidligKontraktOvergivelsesdato { get; set; }
             public string Overgivelseskommunekode { get; set; }

             public CreateAsylovergivelseRequestDto Build()
             {
                 return new CreateAsylovergivelseRequestDto(Overgivelsesdato, Overgivelseskommunekode, TidligCvOvergivelsesdato, TidligKontraktOvergivelsesdato);
             }
        }

        public async Task<GetAsylovergivelseResponseDto> GetAsylovergivelse()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAsylovergivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateAsylovergivelse(UpdateAsylovergivelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAsylovergivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAsylovergivelse(Action<UpdateAsylovergivelseRequestDtoWrapper>? action = null)
        {
            UpdateAsylovergivelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAsylovergivelseInAsylovergivelseV1Facade();
            action?.Invoke(input);
            UpdateAsylovergivelseRequestDto body = input.Build();

            await UpdateAsylovergivelse(body);
        }

        public class UpdateAsylovergivelseRequestDtoWrapper
        {
             public DateTime Overgivelsesdato { get; set; }
             public DateTime? TidligCvOvergivelsesdato { get; set; }
             public DateTime? TidligKontraktOvergivelsesdato { get; set; }
             public string Overgivelseskommunekode { get; set; }
             public string Kommentar { get; set; }

             public UpdateAsylovergivelseRequestDto Build()
             {
                 return new UpdateAsylovergivelseRequestDto(Kommentar, Overgivelsesdato, Overgivelseskommunekode, TidligCvOvergivelsesdato, TidligKontraktOvergivelsesdato);
             }
        }

        protected override AsylovergivelseClient GetServiceClient(HttpClient httpClient) => new AsylovergivelseClient(httpClient);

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
