using Star.CrossDomainTest.TestDataBuilder.DomainModel;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction
{
    public class DefaultValueProvider
    {
        public static object? GetDefaultValue(ParameterDefinitionModel parameterValue)
        {
            if (!parameterValue.IsNullable && parameterValue.DefaultValue == DBNull.Value)
            {
                if (parameterValue.ParameterType.IsEnum)
                {
                    return parameterValue.ParameterType.GetCodeListItems().FirstOrDefault()?.Value;
                }

                if (parameterValue.ParameterType == typeof(Guid))
                {
                    return Guid.NewGuid().ToString();
                }

                if (parameterValue.ParameterType == typeof(bool))
                {
                    return false;
                }

                if (parameterValue.ParameterType == typeof(DateTime))
                {
                    return DateTime.Now;
                }

                if (parameterValue.ParameterType == typeof(DateOnly))
                {
                    return DateOnly.FromDateTime(DateTime.Now);
                }
            }

            return parameterValue.DefaultValue;
        }
    }
}