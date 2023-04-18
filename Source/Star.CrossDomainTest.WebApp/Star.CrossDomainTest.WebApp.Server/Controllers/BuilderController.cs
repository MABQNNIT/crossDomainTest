using Microsoft.AspNetCore.Mvc;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.WebApp.Server.BusinessLogic;
using Star.CrossDomainTest.WebApp.Shared;

namespace Star.CrossDomainTest.WebApp.Server.Controllers
{
    [ApiController]
    public class BuilderController : ControllerBase
    {
        [HttpGet("GetMethodDefinitions")]
        public IEnumerable<MethodDefinitionModel> GetMethodDefinitions()
        {
            var methods = BuilderMethodExtractor.Extract(typeof(TestPersonBuilder));

            return methods.Select(x => new MethodDefinitionModel
            {
                Id = x.Id,
                FullName = x.FullName,
                Name = x.Name,
                Parameters = x.Parameters.Select(p => new ParameterDefinitionModel
                {
                    Name = p.Name,
                    DefaultValue = p.DefaultValue,
                    ParameterType = p.ParameterType.FullName,
                    IsCodeList = p.ParameterType.IsEnum,
                    CodeListItems = p.ParameterType.GetCodeListItems().ToArray()
                }).ToList()
            }).ToList();
        }

        [HttpGet("GetPersonas")]
        public IEnumerable<PersonaModel> GetPersonas()
        {
            return new List<PersonaModel>
            {
                new PersonaModel
                {
                    Id = Guid.NewGuid(),
                    Age = 32, Cpr = "0101010000", Name = "Hans-Age", Actions = new List<BuilderActionModel>
                    {
                        new BuilderActionModel
                        {
                            Id = Guid.NewGuid(), Method = new MethodModel
                            {
                                MethodId = "a", MethodName = "WithCpr", Arguments = new List<MethodArgumentModel>
                                {
                                    new MethodArgumentModel { Name = "cpr", Value = "0101010000" }
                                }
                            }
                        }
                    }
                }
            };
        }

        [HttpPost("Build")]
        public async Task<IActionResult> Post(IEnumerable<BuilderActionModel> actions)
        {
            IEnumerable<MethodCall> methodCalls = actions
                .Select(x => new MethodCall(x.Method.MethodName, x.Method.MethodId, x.Method.Arguments.Select(y => new ParameterValue(y.Name, y.Value))));

            await new BuilderInvoker().Invoke(methodCalls);

            return Ok();
        }
    }
}