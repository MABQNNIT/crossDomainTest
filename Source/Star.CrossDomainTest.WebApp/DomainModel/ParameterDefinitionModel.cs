namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class ParameterDefinitionModel
    {
        public required string Name { get; set; }
        public required Type ParameterType { get; set; }
        public required object? DefaultValue { get; set; }
        public required bool IsCodeList { get; set; }
        public required CodeListItem[] CodeListItems { get; set; }
        public required bool IsSubBuilderAction { get; set; }
    }
}
