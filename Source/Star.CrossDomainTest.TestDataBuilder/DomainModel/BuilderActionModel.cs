namespace Star.CrossDomainTest.TestDataBuilder.DomainModel
{
    public class BuilderActionModel
    {
        public required Guid Id { get; set; }
        public required MethodModel Method { get; set; }
        public string ArgumentString => string.Join(", ", Method.Arguments.Select(x => x.Value));
    }
}
