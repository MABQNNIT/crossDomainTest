#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Ydelsesudstilling.ClientApi.Shared;
using Star.Ydelsesudstilling.ClientApi.V1.Feriedagpenge;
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
    public partial class FeriedagpengeV1Facade : ServiceFacadeBase<FeriedagpengeClient>
    {
        private readonly IYdelsesudstillingDefaultDataProvider _defaultDataProvider;
        private readonly IYdelsesudstillingEndpointProvider _endpointProvider;

        public FeriedagpengeV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IYdelsesudstillingDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IYdelsesudstillingEndpointProvider>();
        }

        public async Task<Guid> CreateFeriedagpengeperiode(CreateFeriedagpengeperiodeRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateFeriedagpengeperiodeAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateFeriedagpengeperiode(Action<CreateFeriedagpengeperiodeRequestDtoWrapper>? action = null)
        {
            CreateFeriedagpengeperiodeRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateFeriedagpengeperiodeInFeriedagpengeV1Facade();
            action?.Invoke(input);
            CreateFeriedagpengeperiodeRequestDto body = input.Build();

            return await CreateFeriedagpengeperiode(body);
        }

        public class CreateFeriedagpengeperiodeRequestDtoWrapper
        {
             public int Ferieafholdelsesaar { get; set; }
             public double Feriedagpengesats { get; set; }
             public DateTime Startdato { get; set; }
             public DateTime Slutdato { get; set; }
             public Guid? FeriedagpengeId { get; set; }
             public double Feriedagpengedage { get; set; }

             public CreateFeriedagpengeperiodeRequestDto Build()
             {
                 return new CreateFeriedagpengeperiodeRequestDto(Ferieafholdelsesaar, Feriedagpengedage, FeriedagpengeId, Feriedagpengesats, Slutdato, Startdato);
             }
        }

        public async Task DeleteFeriedagpengeperiode(Guid feriedagpengeId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteFeriedagpengeperiodeAsync(civilRegistrationIdentifier, feriedagpengeId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetFeriedagpengeperiodeResponseDto> GetFeriedagpengeperiode(int ferieafholdelsesaar)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetFeriedagpengeperiodeAsync(civilRegistrationIdentifier, ferieafholdelsesaar, activeOrganisation, requestUserMetadata));
        }

        protected override FeriedagpengeClient GetServiceClient(HttpClient httpClient) => new FeriedagpengeClient(httpClient);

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
