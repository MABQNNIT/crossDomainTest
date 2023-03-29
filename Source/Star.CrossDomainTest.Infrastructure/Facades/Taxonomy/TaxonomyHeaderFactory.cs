using Star.Foundation.Framework.Security;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using System;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    internal class TaxonomyHeaderFactory
    {
        public static ActiveOrganisationDto CreateActiveOrganisation()
        {
            return new ActiveOrganisationDto(((int)StarApplication.DFDG).ToString(), OrganisationTypeCodeList.STAR);
        }

        public static RequestUserMetadataDto CreateRequestUserMetadata(ISecurityContext securityContext)
        {
            var requestOrganisationStructureDto = securityContext.CallingAuthority.OrganisationType == Foundation.Framework.CodeListEnums.OrganisationTypeCodeList.AndenAktoer
                ? new RequestOrganisationStructureDto(securityContext.ImpersonatedAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.ImpersonatedAuthority.OrganisationType)
                : new RequestOrganisationStructureDto(securityContext.CallingAuthority.OrganisationCode, (OrganisationTypeCodeList)securityContext.CallingAuthority.OrganisationType);

            var requestUserStructureDto = new RequestUserStructureDto((RequestUserTypeCodeList)securityContext.Caller.CallerType, securityContext.Caller.Email, securityContext.Caller.FullName, securityContext.Caller.Identifier);

            return new RequestUserMetadataDto(DateTime.Now, requestOrganisationStructureDto, requestUserStructureDto);
        }
    }
}