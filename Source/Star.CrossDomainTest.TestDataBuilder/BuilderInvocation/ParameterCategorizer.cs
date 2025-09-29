namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    internal static class ParameterCategorizer
    {
        private static readonly Dictionary<Type, ParameterCategory> _map = new Dictionary<Type, ParameterCategory>()
        {
            { typeof(int), ParameterCategory.IntegerNumber },
            { typeof(short), ParameterCategory.IntegerNumber},
            { typeof(long), ParameterCategory.IntegerNumber},
            { typeof(float), ParameterCategory.FloatingPointNumber },
            { typeof(double), ParameterCategory.FloatingPointNumber },
            { typeof(decimal), ParameterCategory.FloatingPointNumber },
            { typeof(DateTime), ParameterCategory.DateTime },
            { typeof(DateOnly), ParameterCategory.DateOnly },
            { typeof(bool), ParameterCategory.Bool },
            { typeof(byte[]), ParameterCategory.ByteArray },
            { typeof(string), ParameterCategory.String },
            { typeof(Guid), ParameterCategory.Guid },
        };


        public static ParameterCategory Categorize(Type type)
        {
            Type actualType = Nullable.GetUnderlyingType(type) ?? type;

            if (_map.TryGetValue(actualType, out ParameterCategory category))
            {
                return category;
            }

            if (actualType.IsEnum)
            {
                return ParameterCategory.Enum;
            }

            return ParameterCategory.Unsupported;
        }
    }
}