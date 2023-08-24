namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class MethodDefinitionModel
    {
        public required string Name { get; init; }
        public required IEnumerable<ParameterDefinitionModel> Parameters { get; init; }
        public required string FullName { get; init; }
        public required string Id { get; init; }
        public required string? Description { get; init; }
        public required IEnumerable<MethodDefinitionModel> SubMethods { get; init; }
    }
}
