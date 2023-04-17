namespace CrossDomainTest.WebApp.Models
{
    public class MethodModel
    {
        public MethodModel(string name, string fullName, string id, IEnumerable<ParameterModel> parameters)
        {
            Name = name;
            FullName = fullName;
            Id = id;
            Parameters = parameters;
        }

        public string Name { get; }
        public IEnumerable<ParameterModel> Parameters { get; }
        public string FullName { get; }
        public string Id { get; }
    }
}
