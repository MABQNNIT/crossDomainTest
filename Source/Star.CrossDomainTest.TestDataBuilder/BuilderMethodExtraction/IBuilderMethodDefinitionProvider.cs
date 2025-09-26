//using Star.AuthAccessEngine.CrossDomainTest;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction
{
    public interface IBuilderMethodDefinitionProvider
    {
        IEnumerable<BuilderMethodDefinition> GetBuilderMethods();
    }
}