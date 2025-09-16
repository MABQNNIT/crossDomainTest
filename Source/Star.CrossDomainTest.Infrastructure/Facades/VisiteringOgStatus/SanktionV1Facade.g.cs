#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.VisiteringOgStatus.ClientApi.V1.Sanktion;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.VisiteringOgStatus
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class SanktionV1Facade : ServiceFacadeBase<SanktionClient>
    {
        private readonly IVisiteringOgStatusDefaultDataProvider _defaultDataProvider;
        private readonly IVisiteringOgStatusEndpointProvider _endpointProvider;

        public SanktionV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IVisiteringOgStatusEndpointProvider>();
        }

        public async Task<Guid> CreateSanktion(CreateSanktionRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateSanktionAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateSanktion(Action<CreateSanktionRequestDtoWrapper>? action = null)
        {
            CreateSanktionRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateSanktionInSanktionV1Facade();
            action?.Invoke(input);
            CreateSanktionRequestDto body = input.Build();

            return await CreateSanktion(body);
        }

        public class CreateSanktionRequestDtoWrapper
        {
             public int IndberettendeAkasse { get; set; }
             public NUPHSanktionTypeCodeList SanktionType { get; set; }
             public NUPHSanktionAarsagTypeCodeList? SanktionAarsagType { get; set; }
             public DateTime VirkningFraDato { get; set; }
             public DateTime? Foraeldelsesdato { get; set; }
             public DateTime? Gentagelsesvirkningsdato { get; set; }
             public DateTime? Udstaaelsesdato { get; set; }
             public Guid? SanktionIdentifier { get; set; }

             public CreateSanktionRequestDto Build()
             {
                 return new CreateSanktionRequestDto(Foraeldelsesdato, Gentagelsesvirkningsdato, IndberettendeAkasse, SanktionAarsagType, SanktionIdentifier, SanktionType, Udstaaelsesdato, VirkningFraDato);
             }
        }

        public async Task DeleteSanktion(Guid sanktionIdentifier, string berigtigelseskommentar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteSanktionAsync(civilRegistrationIdentifier, sanktionIdentifier, berigtigelseskommentar, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetSanktionResponseDto> GetSanktion(Guid sanktionIdentifier, DateTime? skaeringsdato)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSanktionAsync(civilRegistrationIdentifier, sanktionIdentifier, skaeringsdato, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetSanktionResponseDto> GetSanktioner(DateTime? skaeringsdato)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetSanktionerAsync(civilRegistrationIdentifier, skaeringsdato, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateSanktion(Guid sanktionIdentifier, UpdateSanktionRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateSanktionAsync(civilRegistrationIdentifier, sanktionIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateSanktion(Guid sanktionIdentifier, Action<UpdateSanktionRequestDtoWrapper>? action = null)
        {
            UpdateSanktionRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateSanktionInSanktionV1Facade();
            action?.Invoke(input);
            UpdateSanktionRequestDto body = input.Build();

            await UpdateSanktion(sanktionIdentifier, body);
        }

        public class UpdateSanktionRequestDtoWrapper
        {
             public int IndberettendeAkasse { get; set; }
             public NUPHSanktionTypeCodeList SanktionType { get; set; }
             public NUPHSanktionAarsagTypeCodeList? SanktionAarsagType { get; set; }
             public DateTime VirkningFraDato { get; set; }
             public DateTime? Foraeldelsesdato { get; set; }
             public DateTime? Gentagelsesvirkningsdato { get; set; }
             public DateTime? Udstaaelsesdato { get; set; }

             public UpdateSanktionRequestDto Build()
             {
                 return new UpdateSanktionRequestDto(Foraeldelsesdato, Gentagelsesvirkningsdato, IndberettendeAkasse, SanktionAarsagType, SanktionType, Udstaaelsesdato, VirkningFraDato);
             }
        }

        protected override SanktionClient GetServiceClient(HttpClient httpClient) => new SanktionClient(httpClient);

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
