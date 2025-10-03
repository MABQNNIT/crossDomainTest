using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction
{
    internal interface IBuilderMethodExtractor
    {
        IEnumerable<BuilderMethodDefinition> Extract(Type builderType);
    }
}