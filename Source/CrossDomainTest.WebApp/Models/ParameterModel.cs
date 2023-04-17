namespace CrossDomainTest.WebApp.Models
{
    public class ParameterModel
    {
        public ParameterModel(string name, Type parameterType, object? defaultValue)
        {
            Name = name;
            InputType = ResolveInputType(parameterType);
            DefaultValue = GetDefaultValue(defaultValue, parameterType);
            IsCodeList = parameterType.IsEnum;
            CodeListValues = IsCodeList ? parameterType.GetCodeListItems().ToArray() : Array.Empty<CodeListItem>();
        }

        private string? GetDefaultValue(object? defaultValue, Type type)
        {
            string value = defaultValue?.ToString();

            if (!string.IsNullOrEmpty(value))
            {
                return value;
            }

            if (type.IsValueType)
            {
                return Activator.CreateInstance(type)?.ToString();
            }
            return null;
        }

        private string? ResolveInputType(Type type)
        {
            if (type.In(typeof(DateTime), typeof(DateTime?)))
            {
                return "datetime-local";
            }
            else if (type.In(typeof(int), typeof(double), typeof(int?), typeof(double?)))
            {
                return "number";
            }
            else
            {
                return "text";
            }
        }

        public string Name { get; }
        public string? DefaultValue { get; }
        public string InputType { get; }
        public bool IsCodeList { get; }
        public CodeListItem[] CodeListValues { get; }
    }
}
