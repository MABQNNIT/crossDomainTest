using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.Foundation.Framework.Codelists;

namespace Star.CrossDomainTest.TestDataBuilder.DomainModel
{
    public record ParameterDefinition
    {
        public required string Name { get; init; }
        public required string? DefaultValue { get; init; }
        //public required Type ParameterType { get; init; }

        public required bool IsNullable { get; init; }
        public required ParameterCategory Category { get; init; }
        public bool IsRequired => !IsNullable;
        public CodeList? CodeList { get; init; }
    }
}
