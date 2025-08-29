#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using Star.EksterneData.ClientApi.Shared;
using Star.EksterneData.ClientApi.V1.Borgerstamdata;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers;
using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Extensions;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class BorgerstamdataV1Facade : ServiceFacadeBase<BorgerstamdataClient>
    {
        private readonly IEksterneDataDefaultDataProvider _defaultDataProvider;
        private readonly IEksterneDataEndpointProvider _endpointProvider;

        public BorgerstamdataV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IEksterneDataDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IEksterneDataEndpointProvider>();
        }

        public async Task UpdateBorgerstamdata(UpdateBorgerstamdataRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateBorgerstamdataAsync(civilRegistrationIdentifier, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateBorgerstamdata(Action<UpdateBorgerstamdataRequestDtoWrapper>? action = null)
        {
            UpdateBorgerstamdataRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateBorgerstamdataInBorgerstamdataV1Facade();
            action?.Invoke(input);
            UpdateBorgerstamdataRequestDto body = input.Build();

            await UpdateBorgerstamdata(body);
        }

        public class UpdateBorgerstamdataRequestDtoWrapper
        {
             public PersonstatusStrukturDto PersonstatusStruktur { get; set; }
             public NavneStrukturDto NavneStruktur { get; set; }
             public int? Koen { get; set; }
             public Boolean NordiskBorger { get; set; }
             public int? Civilstandstype { get; set; }
             public string Bopaelskommunekode { get; set; }
             public int Statsborgerskab { get; set; }
             public DateTime? Indrejsedato { get; set; }
             public ICollection<PersonnummerhistorikStrukturDto> Personnummerhistorik { get; set; }
             public DateTime? NavneOgAdressebeskyttelseStartdato { get; set; }
             public DateTime? NavneOgAdressebeskyttelseSlutdato { get; set; }
             public AdresseStrukturDto AdresseStruktur { get; set; }

             public UpdateBorgerstamdataRequestDto Build()
             {
                 return new UpdateBorgerstamdataRequestDto(AdresseStruktur, Bopaelskommunekode, Civilstandstype, Indrejsedato, Koen, NavneOgAdressebeskyttelseSlutdato, NavneOgAdressebeskyttelseStartdato, NavneStruktur, NordiskBorger, Personnummerhistorik, PersonstatusStruktur, Statsborgerskab);
             }
        }

        protected override BorgerstamdataClient GetServiceClient(HttpClient httpClient) => new BorgerstamdataClient(httpClient);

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
