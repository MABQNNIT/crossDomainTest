#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Asylovergivelse;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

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

        public async Task CreateAsylOvergivelse(CreateAsylOvergivelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.CreateAsylOvergivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task CreateAsylOvergivelse(Action<CreateAsylOvergivelseRequestDtoWrapper>? action = null)
        {
            CreateAsylOvergivelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAsylOvergivelseInAsylovergivelseV1Facade();
            action?.Invoke(input);
            CreateAsylOvergivelseRequestDto body = input.Build();

            await CreateAsylOvergivelse(body);
        }

        public class CreateAsylOvergivelseRequestDtoWrapper
        {
             public DateTime Overgivelsesdato { get; set; }
             public DateTime? TidligCvOvergivelsesdato { get; set; }
             public DateTime? TidligKontraktOvergivelsesdato { get; set; }
             public string Overgivelseskommunekode { get; set; }

             public CreateAsylOvergivelseRequestDto Build()
             {
                 return new CreateAsylOvergivelseRequestDto(Overgivelsesdato, Overgivelseskommunekode, TidligCvOvergivelsesdato, TidligKontraktOvergivelsesdato);
             }
        }

        public async Task<GetAsylOvergivelseResponseDto> GetAsylOvergivelse()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAsylOvergivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateAsylOvergivelse(UpdateAsylOvergivelseRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAsylOvergivelseAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAsylOvergivelse(Action<UpdateAsylOvergivelseRequestDtoWrapper>? action = null)
        {
            UpdateAsylOvergivelseRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAsylOvergivelseInAsylovergivelseV1Facade();
            action?.Invoke(input);
            UpdateAsylOvergivelseRequestDto body = input.Build();

            await UpdateAsylOvergivelse(body);
        }

        public class UpdateAsylOvergivelseRequestDtoWrapper
        {
             public DateTime Overgivelsesdato { get; set; }
             public DateTime? TidligCvOvergivelsesdato { get; set; }
             public DateTime? TidligKontraktOvergivelsesdato { get; set; }
             public string Overgivelseskommunekode { get; set; }
             public string Kommentar { get; set; }

             public UpdateAsylOvergivelseRequestDto Build()
             {
                 return new UpdateAsylOvergivelseRequestDto(Kommentar, Overgivelsesdato, Overgivelseskommunekode, TidligCvOvergivelsesdato, TidligKontraktOvergivelsesdato);
             }
        }

        protected override AsylovergivelseClient GetServiceClient(HttpClient httpClient) => new AsylovergivelseClient(httpClient);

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
