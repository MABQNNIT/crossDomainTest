using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction
{
    public interface IBuilderMethodExtractor
    {
        IEnumerable<BuilderMethodDefinition> Extract(Type builderType);
    }
}