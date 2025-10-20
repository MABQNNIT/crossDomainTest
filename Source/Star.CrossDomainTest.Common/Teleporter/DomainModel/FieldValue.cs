namespace Star.CrossDomainTest.Common.Teleporter.DomainModel
{
    public record FieldValue
    {
        public required string Value { get; init; }
        public required string TypeName { get; init; }
        //public required string FieldType { get; init; }
    }
}
