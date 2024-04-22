using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public interface ITaxonomyDefaultDataProvider
    {
        EscoStarV1Facade.CreateAliasRequestDtoWrapper GetDefaultDataForCreateAliasInEscoStarV1Facade();
        EscoStarV1Facade.CreateOccupationRequestDtoWrapper GetDefaultDataForCreateOccupationInEscoStarV1Facade();
        EscoStarV1Facade.UpdateAliasRequestDtoWrapper GetDefaultDataForUpdateAliasInEscoStarV1Facade();
        EscoStarV1Facade.UpdateOccupationRequestDtoWrapper GetDefaultDataForUpdateOccupationInEscoStarV1Facade();
        EscoStarV2Facade.CreateHierarchyElementRelationRequestDtoWrapper GetDefaultDataForCreateHierarchyRelationInEscoStarV2Facade();
        EscoStarV2Facade.UpdateAliasRequestDtoWrapper GetDefaultDataForUpdateAliasInEscoStarV2Facade();
        EscoStarV2Facade.UpdateHierarchyElementRelationRequestDtoWrapper GetDefaultDataForUpdateHierarchyRelationInEscoStarV2Facade();
        EscoStarV2Facade.UpdateOccupationRequestDtoWrapper GetDefaultDataForUpdateOccupationInEscoStarV2Facade();
    }
}
