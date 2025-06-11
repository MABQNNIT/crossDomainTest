namespace Star.CrossDomainTest.TestDataBuilder.DomainModel
{
    public class MethodModel
    {
        public required string MethodId { get; set; }
        public required string MethodName { get; set; }
        public required List<MethodArgumentModel> Arguments { get; set; } = new();
        public required string? Description { get; set; }
    }
}
