using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.Shared;

namespace Star.CrossDomainTest.ClientApiGenerator.Tests.TargetDesign;

internal class JobSearchHeaderFactoryDummy
{
    public static ActiveOrganisationDto CreateActiveOrganisation()
    {
        return new ActiveOrganisationDto(((int)StarApplication.DFDG).ToString(), OrganisationTypeCodeList.STAR);
    }

    public static RequestUserMetadataDto CreateRequestUserMetadata()
    {
        var registrationDateTime = DateTime.Now;
        var requestOrganisationStructureDto = new RequestOrganisationStructureDto("OrganisationCode", OrganisationTypeCodeList.Virksomhed);
        var requestUserStructureDto = new RequestUserStructureDto(RequestUserTypeCodeList.CompanyEmployee, "test@test.com", "Caller Fullname", "CallerIdentifier");

        return new RequestUserMetadataDto(registrationDateTime, requestOrganisationStructureDto, requestUserStructureDto);
    }
}