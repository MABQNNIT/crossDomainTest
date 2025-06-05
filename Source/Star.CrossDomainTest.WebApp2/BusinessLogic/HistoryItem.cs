namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public class HistoryItem
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required BuilderMethodInput[] BuilderMethodInputs { get; set; }
    }
}