namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public class MethodArgumentModel
    {
        public string Name { get; set; }
        public string? Value { get; set; }
        public bool IsCodeList { get; set; }
        public IEnumerable<CodeListItem>? CodeListItems { get; set; }
        public string InputType => "text";
    }

    public static class InputTypeResolver
    {
        public static string GetInputType(string typeFullName)
        {
            throw new NotImplementedException();
        }
    }
}
