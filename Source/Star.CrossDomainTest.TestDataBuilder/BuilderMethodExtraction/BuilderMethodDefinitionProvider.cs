//using Star.AuthAccessEngine.CrossDomainTest;
using Star.CrossDomainTest.Common;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction
{
    internal class BuilderMethodDefinitionProvider : IBuilderMethodDefinitionProvider
    {
        private readonly IBuilderMethodExtractor _builderMethodExtractor;

        public BuilderMethodDefinitionProvider(IBuilderMethodExtractor builderMethodExtractor)
        {
            _builderMethodExtractor = builderMethodExtractor;
        }

        public IEnumerable<BuilderMethodDefinition> GetBuilderMethods()
        {
            return _builderMethodExtractor.Extract(typeof(ICrossDomainTestPersonBuilder));
        }
    }
}
