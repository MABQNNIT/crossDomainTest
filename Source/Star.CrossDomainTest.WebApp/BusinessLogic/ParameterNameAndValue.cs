namespace Star.CrossDomainTest.WebApp.BusinessLogic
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