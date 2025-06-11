namespace Star.CrossDomainTest.TestDataBuilder.DomainModel
{
    public class PersonaModel
    {
        public required Guid Id { get; set; }
        public required string Cpr { get; set; }
        public required int Age { get; set; }
        public required string Name { get; set; }
        public required List<MethodModel> MethodCalls { get; set; }
    }
}
