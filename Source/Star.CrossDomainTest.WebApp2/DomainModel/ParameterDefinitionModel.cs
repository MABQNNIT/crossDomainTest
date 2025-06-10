namespace Star.CrossDomainTest.WebApp2.DomainModel
{
    public class ParameterDefinitionModel
    {
        public required string Name { get; set; }
        public required object? DefaultValue { get; set; }
        public required Type ParameterType { get; set; }
        public required bool IsNullable { get; set; }
    }
}
