using System.Diagnostics;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction
{
    [DebuggerDisplay("{Name}")]
    public class Parameter
    {
        public Parameter(string name, Type parameterType, object? defaultValue)
        {
            Name = name;
            ParameterType = parameterType;
            DefaultValue = defaultValue;
        }

        public string Name { get; }
        public Type ParameterType { get; }
        public object? DefaultValue { get; set; }
    }
}
