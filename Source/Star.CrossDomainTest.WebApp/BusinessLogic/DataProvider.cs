using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public static class DataProvider
    {
        public static IEnumerable<MethodDefinitionModel> GetMethodDefinitions()
        {
            var methods = BuilderMethodExtractor.Extract(typeof(TestPersonBuilder));

            return methods.Select(x => new MethodDefinitionModel
            {
                Id = x.Id,
                FullName = x.FullName,
                Name = x.Name,
                Description = x.Description,
                Parameters = x.Parameters.Select(p => new ParameterDefinitionModel
                {
                    Name = p.Name,
                    DefaultValue = p.DefaultValue,
                    ParameterType = p.ParameterType.FullName!,
                    IsCodeList = p.ParameterType.IsEnum,
                    CodeListItems = p.ParameterType.GetCodeListItems().ToArray(),
                }).ToList()
            }).ToList();
        }

        public static IEnumerable<PersonaModel> GetPersonas()
        {
            return new List<PersonaModel>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Age = 32, Cpr = "0101010000", Name = "Hans-Age", MethodCalls = new List<MethodModel>
                    {
                        new()
                        {
                            MethodId = "a", MethodName = "WithCpr", Arguments = new List<MethodArgumentModel>
                            {
                                new()
                                {
                                    Name = "cpr",
                                    Value = "0101010000",
                                    CodeListItems = new List<CodeListItem>(),
                                    IsCodeList = false
                                }
                            },
                            Description = null
                        }
                    }
                }
            };
        }

        public static async Task<TestPerson> Build(IEnumerable<BuilderActionModel> actions)
        {
            IContainerEnvironment environment = EnvironmentLoader.GetEnvironment();

            IEnumerable<MethodCall> methodCalls = actions
                .Select(x => new MethodCall(x.Method.MethodName, x.Method.MethodId, x.Method.Arguments.Select(y => new ParameterValue(y.Name, y.Value))));

            return await new BuilderInvoker().Invoke(methodCalls, environment);
        }
    }
}
