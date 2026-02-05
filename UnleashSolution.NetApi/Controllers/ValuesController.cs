using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UnleashSolution.Library.Interfaces;

namespace UnleashSolution.NetApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly IBizayUnleashService bizayUnleash;

        public ValuesController(IBizayUnleashService bizayUnleash)
        {
            this.bizayUnleash = bizayUnleash;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var value = bizayUnleash.GetValue<string>("ByMarketTest");
            return Ok(value);
        }
    }
}
