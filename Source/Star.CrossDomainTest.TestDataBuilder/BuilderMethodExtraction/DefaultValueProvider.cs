using Star.CrossDomainTest.Common.PersonaProviderLogic;
using Star.Foundation.Framework.Codelists;
using System.Reflection;

namespace Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction
{
    internal class DefaultValueProvider
    {
        public static string? GetDefaultStringValue(ParameterInfo parameter)
        {
            return ValueConverter.ConvertToString(GetDefaultValue(parameter));
        }

        public static object? GetDefaultValue(ParameterInfo parameter)
        {
            if (!parameter.IsNullable() && parameter.DefaultValue == DBNull.Value)
            {
                if (parameter.ParameterType.IsCodeList())
                {
                    return parameter.ParameterType.GetCodeList().Items.FirstOrDefault()?.Value;
                }

                if (parameter.ParameterType.IsEnum)
                {
                    return 1;
                }

                if (parameter.ParameterType == typeof(Guid))
                {
                    return Guid.NewGuid();
                }

                if (parameter.ParameterType == typeof(bool))
                {
                    return false;
                }

                if (parameter.ParameterType == typeof(DateTime))
                {
                    return DateTime.Now;
                }

                if (parameter.ParameterType == typeof(DateOnly))
                {
                    return DateOnly.FromDateTime(DateTime.Now);
                }
            }

            return parameter.DefaultValue;
        }

        //public static object? GetDefaultValue(ParameterDefinition parameterValue)
        //{
        //    if (!parameterValue.IsNullable && parameterValue.DefaultValue == DBNull.Value)
        //    {
        //        if (parameterValue.ParameterType.IsEnum)
        //        {
        //            return parameterValue.ParameterType.GetCodeListItems().FirstOrDefault()?.Value;
        //        }

        //        if (parameterValue.ParameterType == typeof(Guid))
        //        {
        //            return Guid.NewGuid().ToString();
        //        }

        //        if (parameterValue.ParameterType == typeof(bool))
        //        {
        //            return false;
        //        }

        //        if (parameterValue.ParameterType == typeof(DateTime))
        //        {
        //            return DateTime.Now;
        //        }

        //        if (parameterValue.ParameterType == typeof(DateOnly))
        //        {
        //            return DateOnly.FromDateTime(DateTime.Now);
        //        }
        //    }

        //    return parameterValue.DefaultValue;
        //}
    }
}