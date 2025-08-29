#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Ydelsesudstilling.ClientApi.Shared;
using Star.Ydelsesudstilling.ClientApi.V1.Efterloensudbetaling;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EfterloensudbetalingV1Facade : ServiceFacadeBase<EfterloensudbetalingClient>
    {
        private readonly IYdelsesudstillingDefaultDataProvider _defaultDataProvider;
        private readonly IYdelsesudstillingEndpointProvider _endpointProvider;

        public EfterloensudbetalingV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IYdelsesudstillingDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IYdelsesudstillingEndpointProvider>();
        }

        public async Task<Guid> CreateEfterloensudbetaling(CreateEfterloensudbetalingRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateEfterloensudbetalingAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateEfterloensudbetaling(Action<CreateEfterloensudbetalingRequestDtoWrapper>? action = null)
        {
            CreateEfterloensudbetalingRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEfterloensudbetalingInEfterloensudbetalingV1Facade();
            action?.Invoke(input);
            CreateEfterloensudbetalingRequestDto body = input.Build();

            return await CreateEfterloensudbetaling(body);
        }

        public class CreateEfterloensudbetalingRequestDtoWrapper
        {
             public Guid? EfterloensudbetalingId { get; set; }
             public string Udbetalingsmaaned { get; set; }
             public double UdbetalteTimer { get; set; }
             public double EfterloenTimesatsUdenPension { get; set; }
             public double FradragIKroner { get; set; }
             public ICollection<DagMedBelaegningDto> DageMedBelaegning { get; set; }
             public double? TimerFrivilligtUloennetArbejde { get; set; }

             public CreateEfterloensudbetalingRequestDto Build()
             {
                 return new CreateEfterloensudbetalingRequestDto(DageMedBelaegning, EfterloensudbetalingId, EfterloenTimesatsUdenPension, FradragIKroner, TimerFrivilligtUloennetArbejde, Udbetalingsmaaned, UdbetalteTimer);
             }
        }

        public async Task DeleteEfterloensudbetaling(Guid efterloensudbetalingId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteEfterloensudbetalingAsync(efterloensudbetalingId, civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetEfterloensudbetalingResponseDto> GetEfterloensudbetalinger(string startEfterloensmaaned, string slutEfterloensmaaned)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEfterloensudbetalingerAsync(civilRegistrationIdentifier, startEfterloensmaaned, slutEfterloensmaaned, activeOrganisation, requestUserMetadata));
        }

        protected override EfterloensudbetalingClient GetServiceClient(HttpClient httpClient) => new EfterloensudbetalingClient(httpClient);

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
