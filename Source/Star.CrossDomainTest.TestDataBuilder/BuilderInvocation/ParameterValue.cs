using System.Diagnostics;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    [DebuggerDisplay("{Name} {Value}")]
    public class ParameterValue : ICloneable<ParameterValue>
    {
        public required string Name { get; set; }
        public required bool Required { get; set; }
        public required object? Value { get; set; }
        public required Type Type { get; set; }

        public ParameterValue Clone()
        {
            return new ParameterValue
            {
                Name = Name,
                Required = Required,
                Value = Value,
                Type = Type
            };
        }
    }
}