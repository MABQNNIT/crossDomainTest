using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.TestDataBuilder.DomainModel
{
    public record BuilderMethodDefinition
    {
        public required string Name { get; init; }
        public required IEnumerable<ParameterDefinitionModel> Parameters { get; init; }
        public required string FullName { get; init; }
        public required string UniqueId { get; init; }
        public required string? Description { get; init; }
        public StarApplication? ParentDomain { get; init; }
    }
}
