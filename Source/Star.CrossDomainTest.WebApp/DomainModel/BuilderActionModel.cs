namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class BuilderActionModel
    {
        public Guid Id { get; set; }
        public MethodModel Method { get; set; }
        public string ArgumentString => string.Join(", ", Method.Arguments.Select(x => x.Value));
    }
}
