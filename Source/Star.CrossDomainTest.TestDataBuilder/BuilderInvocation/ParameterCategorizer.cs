namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
{
    internal static class ParameterCategorizer
    {
        private static readonly Dictionary<Type, ParameterCategory> _map = new Dictionary<Type, ParameterCategory>()
        {
            { typeof(int), ParameterCategory.Int },
            { typeof(short), ParameterCategory.Short },
            { typeof(float), ParameterCategory.Float },
            { typeof(double), ParameterCategory.Double },
            { typeof(decimal), ParameterCategory.Decimal },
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