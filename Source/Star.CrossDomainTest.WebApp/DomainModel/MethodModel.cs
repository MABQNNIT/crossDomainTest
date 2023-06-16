namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class MethodModel
    {
        public string MethodId { get; set; }
        public string MethodName { get; set; }
        public List<MethodArgumentModel> Arguments { get; set; } = new List<MethodArgumentModel>();
        public string? Description { get; set; }
    }
}
