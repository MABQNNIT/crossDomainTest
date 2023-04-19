namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class ParameterDefinitionModel
    {
        public string Name { get; set; }
        public string ParameterType { get; set; }
        public object? DefaultValue { get; set; }
        public bool IsCodeList { get; set; }
        public CodeListItem[] CodeListItems { get; set; }
    }
}
