using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public static class MethodDefinitionProvider
    {
        public static IEnumerable<MethodDefinitionModel> GetMethodDefinitions()
        {
            var methods = BuilderMethodExtractor.Extract(typeof(TestPersonBuilder));

            return methods.Select(BuildMethodDefinition).ToList();
        }

        private static MethodDefinitionModel BuildMethodDefinition(Method method)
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
                    ParameterType = p.ParameterType.FullName,
                    IsCodeList = p.ParameterType.IsEnum,
                    CodeListItems = p.ParameterType.GetCodeListItems().ToArray(),
                }).ToList(),
                SubMethods = method.SubMethods.Select(BuildMethodDefinition).ToList()
            };
        }
    }
}
