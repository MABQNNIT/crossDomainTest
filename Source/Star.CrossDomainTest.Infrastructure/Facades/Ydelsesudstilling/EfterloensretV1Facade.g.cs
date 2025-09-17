#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.Foundation.CodeLists;
using Star.Foundation.CodeLists;
using Star.Borgerkommunikation.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.CodeLists;
using Star.Ydelsesudstilling.ClientApi.V1.Efterloensret;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.Foundation.Framework.Extensions;
using Star.CrossDomainTest.Common.Helpers;
using Star.Foundation.ClientApi;
using Star.Foundation.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Ydelsesudstilling
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EfterloensretV1Facade : ServiceFacadeBase<EfterloensretClient>
    {
        private readonly IYdelsesudstillingDefaultDataProvider _defaultDataProvider;
        private readonly IYdelsesudstillingEndpointProvider _endpointProvider;

        public EfterloensretV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IYdelsesudstillingDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IYdelsesudstillingEndpointProvider>();
        }

        public async Task<Guid> CreateEfterloensret(CreateEfterloensretRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateEfterloensretAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task<Guid> CreateEfterloensret(Action<CreateEfterloensretRequestDtoWrapper>? action = null)
        {
            CreateEfterloensretRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForCreateEfterloensretInEfterloensretV1Facade();
            action?.Invoke(input);
            CreateEfterloensretRequestDto body = input.Build();

            return await CreateEfterloensret(body);
        }

        public class CreateEfterloensretRequestDtoWrapper
        {
             public EfterloensbevisDto Efterloensbevis { get; set; }
             public EfterloensovergangDto Efterloensovergang { get; set; }
             public EfterloensophoerDto Efterloensophoer { get; set; }
             public ICollection<EfterloenspraemieUdbetalingDto> EfterloenspraemieUdbetalinger { get; set; }
             public Guid? EfterloensretId { get; set; }

             public CreateEfterloensretRequestDto Build()
             {
                 return new CreateEfterloensretRequestDto(Efterloensbevis, Efterloensophoer, Efterloensovergang, EfterloenspraemieUdbetalinger, EfterloensretId);
             }
        }

        public async Task DeleteEfterloensret(Guid efterloensretId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.DeleteEfterloensretAsync(civilRegistrationIdentifier, efterloensretId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetEfterloensretResponseDto> GetEfterloensret()
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetEfterloensretAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata));
        }

        protected override EfterloensretClient GetServiceClient(HttpClient httpClient) => new EfterloensretClient(httpClient);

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
