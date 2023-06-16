namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class MethodDefinitionModel
    {
        public string Name { get; set; }
        public IEnumerable<ParameterDefinitionModel> Parameters { get; set; }
        public string FullName { get; set; }
        public string Id { get; set; }
        public string? Description { get; set; }
    }
}
