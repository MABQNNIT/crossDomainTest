using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.WebApp.BusinessLogic;
using Star.CrossDomainTest.WebApp.Helpers;

namespace Star.CrossDomainTest.WebApp.DomainModel
{
    public static class MethodDefinitionProvider
    {
        public static IEnumerable<MethodDefinitionModel> GetMethodDefinitions()
        {
            IEnumerable<BuilderMethod> methods = BuilderMethodExtractor.Extract(typeof(TestPersonBuilder));

            return methods.Select(BuildMethodDefinition).ToList();
        }

        private static MethodDefinitionModel BuildMethodDefinition(BuilderMethod method)
        {
            return new MethodDefinitionModel
            {
                Id = method.Id,
                FullName = method.FullName,
                Name = method.Name,
                Description = method.Description,
                Parameters = method.Parameters.Select(p => new ParameterDefinitionModel
                {
                    Name = p.Name,
                    DefaultValue = p.DefaultValue,
                    ParameterType = p.ParameterType,
                    IsCodeList = p.ParameterType.IsEnum,
                    CodeListItems = p.ParameterType.GetCodeListItems().ToArray(),
                    IsSubBuilderAction = p.ParameterType.IsGenericType && p.ParameterType.GetGenericTypeDefinition() == typeof(Action<>)
                }).ToList(),
                SubMethods = method.SubMethods.Select(BuildMethodDefinition).ToList()
            };
        }
    }
}
