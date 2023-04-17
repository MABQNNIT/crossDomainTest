namespace CrossDomainTest.WebApp.Models
{
    public class CodeListItem
    {
        public CodeListItem(string name, int value)
        {
            Name = name;
            Value = value;
        }

        public string Name { get; }
        public int Value { get; }
    }
}
