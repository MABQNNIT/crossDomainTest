namespace Star.CrossDomainTest.Common.Teleporter.DomainModel
{
    public struct Table
    {
        public required string Name { get; init; }
        public required string Schema { get; init; }
        public required int ObjectId { get; init; }
        public override string ToString() => $"{Schema}.{Name}";
        public string ToStringWithBrackets() => $"[{Schema}].[{Name}]";
        public string Alias => $"t{ObjectId}";
        //public Table GetHistoryTable() => new Table { Schema = Schema, ObjectId = 0, Name = Name + "History" };
    }
}
