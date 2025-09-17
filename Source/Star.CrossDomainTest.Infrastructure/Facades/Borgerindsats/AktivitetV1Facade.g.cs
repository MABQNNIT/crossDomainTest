#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.Borgerindsats.CodeLists;
using Star.VisiteringOgStatus.CodeLists;
using Star.Borgerindsats.ClientApi.V1.Aktivitet;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class AktivitetV1Facade : ServiceFacadeBase<AktivitetClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public AktivitetV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task<Guid> CreateAktivitet(CreateAktivitetRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateAktivitetAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateAktivitet(Action<CreateAktivitetRequestDtoWrapper>? action = null)
        {
            CreateAktivitetRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateAktivitetInAktivitetV1Facade();
            action?.Invoke(input);
            CreateAktivitetRequestDto body = input.Build();

            return await CreateAktivitet(body);
        }

        public class CreateAktivitetRequestDtoWrapper
        {
             public AktivitetDto Aktivitet { get; set; }

             public CreateAktivitetRequestDto Build()
             {
                 return new CreateAktivitetRequestDto(Aktivitet);
             }
        }

        public async Task<GetAktivitetResponseDto> GetAktivitet(Guid activityIdentifier)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAktivitetAsync(civilRegistrationIdentifier, activityIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetAktiviteterResponseDto> GetAktiviteter()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetAktiviteterAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetJobcenterAktiviteterDto> GetJobcenterAktiviteter(DateTime fraDato, DateTime tilDato, Boolean aendretIPerioden, int sideNummer, int sideStoerrelse, AktivitetsTypeCodeList? aktivitetsType)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetJobcenterAktiviteterAsync(fraDato, tilDato, aendretIPerioden, sideNummer, sideStoerrelse, aktivitetsType, activeOrganisation, requestUserMetadata));
        }

        public async Task<GetTilskudsansaettelserResponseDto> GetTilskudsanseattelser()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetTilskudsanseattelserAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        public async Task<VirksomhedsaktiviteterDto> GetVirksomhedsaktiviteter(DateTime startdato, DateTime? slutdato, string cvr, string pNummer)
        {
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetVirksomhedsaktiviteterAsync(startdato, slutdato, cvr, pNummer, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateAktivitet(Guid activityIdentifier, UpdateAktivitetRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateAktivitetAsync(activityIdentifier, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateAktivitet(Guid activityIdentifier, Action<UpdateAktivitetRequestDtoWrapper>? action = null)
        {
            UpdateAktivitetRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateAktivitetInAktivitetV1Facade();
            action?.Invoke(input);
            UpdateAktivitetRequestDto body = input.Build();

            await UpdateAktivitet(activityIdentifier, body);
        }

        public class UpdateAktivitetRequestDtoWrapper
        {
             public AktivitetDto Aktivitet { get; set; }

             public UpdateAktivitetRequestDto Build()
             {
                 return new UpdateAktivitetRequestDto(Aktivitet);
             }
        }

        protected override AktivitetClient GetServiceClient(HttpClient httpClient) => new AktivitetClient(httpClient);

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
