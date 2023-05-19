namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class PersonaModel
    {
        public Guid Id { get; set; }
        public string Cpr { get; set; }
        public int Age { get; set; }
        public string Name { get; set; }
        //public List<BuilderActionModel> Actions { get; set; }
        public List<MethodModel> MethodCalls { get; set; }
    }
}
