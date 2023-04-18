namespace Star.CrossDomainTest.WebApp.Shared
{
    public class MethodArgumentModel
    {
        public string Name { get; set; }
        public string? Value { get; set; }
        public bool IsCodeList { get; set; }
        public IEnumerable<CodeListItem>? CodeListItems { get; set; }
        public string InputType => "text";
    }
}
