namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class ParameterNameAndValue
    {
        public ParameterNameAndValue(string name, string? value)
        {
            Name = name;
            Value = value;
        }

        public string Name { get; }
        public string? Value { get; }
    }
}