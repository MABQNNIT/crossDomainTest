namespace Star.CrossDomainTest.Common.BuilderInvocation
{
    public class ParameterValue : ICloneable<ParameterValue>
    {
        public required string Name { get; init; }
        public string? Value { get; init; }

        public ParameterValue Clone()
        {
            return new ParameterValue
            {
                Name = Name,
                Value = Value
            };
        }
    }
}