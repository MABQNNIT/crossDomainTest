#nullable disable
using Star;
using Star.CrossDomainTest.Infrastructure.Facades.Taxonomy;
using Star.Taxonomy.Esco.Services.ClientApi.Shared;
using Star.Taxonomy.Esco.Services.ClientApi.V2.EscoStar;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy_ext;

public class TaxonomyDefaultDataProvider : ITaxonomyDefaultDataProvider
{
    public EscoStarV1Facade.CreateAliasRequestDtoWrapper GetDefaultDataForCreateAliasInEscoStarV1Facade()
    {
        throw new NotImplementedException();
    }

    public EscoStarV1Facade.CreateOccupationRequestDtoWrapper GetDefaultDataForCreateOccupationInEscoStarV1Facade()
    {
        return new EscoStarV1Facade.CreateOccupationRequestDtoWrapper
        {
            Occupation = new(
                additionalInformation: "Version 1.0",
                descriptionDa: "123",
                escoStarStatus: EscoStarStatusCodeList.Fravalgt,
                escoStarType: EscoStarTypeCodeList.IkkeDefineret,
                iscoCode: "0",
                iscoGroup: null,
                parentConceptUriDa: null,
                preferredLabelDa: "Militært arbejde"
                )
        };
    }

    public EscoStarV1Facade.UpdateAliasRequestDtoWrapper GetDefaultDataForUpdateAliasInEscoStarV1Facade()
    {
        throw new NotImplementedException();
    }

    public EscoStarV1Facade.UpdateOccupationRequestDtoWrapper GetDefaultDataForUpdateOccupationInEscoStarV1Facade()
    {
        throw new NotImplementedException();
    }

    public EscoStarV2Facade.UpdateAliasRequestDtoWrapper GetDefaultDataForUpdateAliasInEscoStarV2Facade()
    {
        throw new NotImplementedException();
    }

    public EscoStarV2Facade.UpdateOccupationRequestDtoWrapper GetDefaultDataForUpdateOccupationInEscoStarV2Facade()
    {
        return new EscoStarV2Facade.UpdateOccupationRequestDtoWrapper
        {
            Occupation = new(
                additionalInformation: "Version 1.0",
                descriptionDa: "123",
                escoStarStatus: EscoStarStatusCodeList.Inaktiv,
                escoStarType: EscoStarTypeCodeList.IkkeDefineret,
                preferredLabelDa: "Militært arbejde",
                conceptUriDa: "TestConceptsUriDa",
                euescoStatusType: EuEscoStatusTypeCodeList.Opdateret
            )
        };
    }

    public EscoStarV2Facade.CreateHierarchyElementRelationRequestDtoWrapper GetDefaultDataForCreateHierarchyRelationInEscoStarV2Facade()
    {
        throw new NotImplementedException();
    }

    public EscoStarV2Facade.UpdateHierarchyElementRelationRequestDtoWrapper GetDefaultDataForUpdateHierarchyRelationInEscoStarV2Facade()
    {
        throw new NotImplementedException();
    }
}