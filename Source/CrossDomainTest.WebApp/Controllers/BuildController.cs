using CrossDomainTest.WebApp.BusinessLogic;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace CrossDomainTest.WebApp.Controllers
{
    public class BuildController : Controller
    {
        [HttpPost("build")]
        public async Task<IActionResult> Build(List<Dictionary<string, string?>> payload)
        {
            await new BuilderInvoker().Invoke(payload);
            return Ok();
        }

        [HttpPost("download")]
        public IActionResult Download(string name, string payload)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(payload);
            return File(bytes, "application/json", $"{name}.json");
        }
    }
}
