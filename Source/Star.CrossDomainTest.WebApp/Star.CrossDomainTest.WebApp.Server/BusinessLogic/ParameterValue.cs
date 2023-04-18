namespace Star.CrossDomainTest.WebApp.Server.BusinessLogic
{
    public class ParameterValue
    {
        public ParameterValue(string name, string? value)
        {
            Name = name;
            Value = value;
        }

        public string Name { get; }
        public string? Value { get; }
    }
}