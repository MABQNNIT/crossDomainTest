namespace Star.CrossDomainTest.WebApp.Shared
{
    public class PersonaModel
    {
        public Guid Id { get; set; }
        public string Cpr { get; set; }
        public int Age { get; set; }
        public string Name { get; set; }
        public List<BuilderActionModel> Actions { get; set; }
    }
}
