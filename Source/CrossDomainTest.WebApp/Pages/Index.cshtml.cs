using CrossDomainTest.WebApp.BusinessLogic;
using CrossDomainTest.WebApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace CrossDomainTest.WebApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private ContainerEnvironment _containerEnvironment;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public async Task OnGet()
        {
            _containerEnvironment = new ContainerEnvironmentBuilder()
                .WithProfileData()
                .WithStagingDwh()
                .WithJobSearchDb()
                .Build();

            //await _containerEnvironment.StartAll();

            Methods = MapMethod(BuilderMethodExtractor.Extract(typeof(TestPersonBuilder)).ToArray());
        }

        private MethodModel[] MapMethod(Method[] methods)
        {
            return methods.Select(x => new MethodModel(x.Name, x.FullName, x.Id, x.Parameters.Select(MapParameters))).ToArray();
        }

        private ParameterModel MapParameters(Parameter parameter)
        {
            return new ParameterModel(parameter.Name, parameter.ParameterType, parameter.DefaultValue);
        }

        public MethodModel[] Methods { get; set; }
    }
}