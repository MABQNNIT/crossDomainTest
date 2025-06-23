namespace Star.CrossDomainTest.TestDataBuilder.DomainModel
{
    public class MethodArgumentModel
    {
        public required string Name { get; init; }
        public required string? Value { get; set; }
        public required bool IsCodeList { get; set; }
        public required IEnumerable<CodeListItem>? CodeListItems { get; set; }
    }
}
