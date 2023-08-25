namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class MethodArgumentModel
    {
        public required string Name { get; init; }
        public required string? Value { get; set; }
        public required bool IsCodeList { get; set; }
        public required IEnumerable<CodeListItem>? CodeListItems { get; set; }
        public string InputType { get; set; }
        public bool Visible { get; set; }
    }
}
