#nullable enable
#pragma warning disable CS8618 //Non-nullable property
using Microsoft.Extensions.DependencyInjection;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Rehabiliteringsforloeb;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class RehabiliteringsforloebV1Facade : ServiceFacadeBase<RehabiliteringsforloebClient>
    {
        private readonly IBorgerindsatsDefaultDataProvider _defaultDataProvider;
        private readonly IBorgerindsatsEndpointProvider _endpointProvider;

        public RehabiliteringsforloebV1Facade(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
        {
            _defaultDataProvider = serviceProvider.GetRequiredService<IBorgerindsatsDefaultDataProvider>();
            _endpointProvider = serviceProvider.GetRequiredService<IBorgerindsatsEndpointProvider>();
        }

        public async Task<Guid> CreateRehabiliteringsforloeb(Guid? rehabiliteringsforloebId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            return await Execute(x => x.CreateRehabiliteringsforloebAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata, requestId));
        }

        public async Task<GetRehabiliteringsforloebResponseDto> GetRehabiliteringsforloeb(Guid? rehabiliteringsforloebId)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);

            return await Execute(x => x.GetRehabiliteringsforloebAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata));
        }

        public async Task UpdateRehabiliteringsforloeb(Guid rehabiliteringsforloebId, UpdateRehabiliteringsforloebRequestDto body)
        {
            string civilRegistrationIdentifier = TestPerson.CivilRegistrationIdentifier;
            ActiveOrganisationDto activeOrganisation = CreateActiveOrganisation(SecurityContext);
            RequestUserMetadataDto requestUserMetadata = CreateRequestUserMetadata(SecurityContext);
            string requestId = Guid.NewGuid().ToString();

            await Execute(x => x.UpdateRehabiliteringsforloebAsync(civilRegistrationIdentifier, rehabiliteringsforloebId, activeOrganisation, requestUserMetadata, requestId, body));
        }

        public async Task UpdateRehabiliteringsforloeb(Guid rehabiliteringsforloebId, Action<UpdateRehabiliteringsforloebRequestDtoWrapper>? action = null)
        {
            UpdateRehabiliteringsforloebRequestDtoWrapper input = _defaultDataProvider.GetDefaultDataForUpdateRehabiliteringsforloebInRehabiliteringsforloebV1Facade();
            action?.Invoke(input);
            UpdateRehabiliteringsforloebRequestDto body = input.Build();

            await UpdateRehabiliteringsforloeb(rehabiliteringsforloebId, body);
        }

        public class UpdateRehabiliteringsforloebRequestDtoWrapper
        {
             public RehabiliteringsforloebStatusCodeList RehabiliteringsforloebStatus { get; set; }
             public Guid? IndstillingId { get; set; }
             public string Berigtigelseskommentar { get; set; }

             public UpdateRehabiliteringsforloebRequestDto Build()
             {
                 return new UpdateRehabiliteringsforloebRequestDto(Berigtigelseskommentar, IndstillingId, RehabiliteringsforloebStatus);
             }
        }

        protected override RehabiliteringsforloebClient GetServiceClient(HttpClient httpClient) => new RehabiliteringsforloebClient(httpClient);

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
