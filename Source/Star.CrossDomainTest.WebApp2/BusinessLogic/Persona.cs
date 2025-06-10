namespace Star.CrossDomainTest.WebApp2.BusinessLogic
{
    public class Persona
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required BuilderMethodInput[] BuilderMethodInputs { get; set; }
    }
}